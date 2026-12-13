using System.Text.Json;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Grilles tarifaires publiées, une par niveau (comptable) : Finance en tire l'échéancier de chaque inscription.</summary>
public sealed class EtapeTarifs : IEtape
{
    public string Nom => "Finance : grilles tarifaires";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var comptable = c.Compte(EtapeComptes.Comptable, c.Calavi);
        var annee = c.Etat.Requis("annee:2026-2027");
        foreach (var grille in c.Jeu.Finance.GetProperty("grilles").EnumerateArray().Where(g => JeuLauriers.Texte(g, "statut") == "publiee"))
        {
            var frais = Frais(grille.GetProperty("lignes"));
            foreach (var niveau in grille.GetProperty("niveaux").EnumerateArray().Select(n => Correspondances.Niveau(n.GetString()!)))
            {
                var cle = $"grille:{niveau}";
                if (c.Etat.Fait(cle))
                {
                    continue;
                }

                var chemin = $"/api/finance/v1/grilles-tarifaires/{annee}/{niveau}";
                await c.Api.PutAsync(chemin, new { frais }, comptable, ct);
                c.Etat.Noter(cle, await c.Api.PostAsync<Guid>($"{chemin}/publication", null, comptable, ct));
            }
        }

        ContexteAmorcage.Journal("Grilles tarifaires publiées.");
    }

    /// <summary>Les tranches de scolarité du jeu deviennent un frais en plusieurs échéances (une par trimestre).</summary>
    internal static List<object> Frais(JsonElement lignes)
    {
        var liste = lignes.EnumerateArray().ToList();
        var tranches = liste.Where(l => JeuLauriers.Texte(l, "libelle").StartsWith("Scolarité", StringComparison.Ordinal)).ToList();
        var frais = new List<object>
        {
            new { type = "Scolarite", libelle = "Scolarité", montant = tranches.Sum(t => t.GetProperty("montant").GetInt64()), nombreEcheances = tranches.Count, obligatoire = true },
        };
        foreach (var ligne in liste.Except(tranches))
        {
            var libelle = JeuLauriers.Texte(ligne, "libelle");
            var (type, echeances, montant) = libelle switch
            {
                "Frais d’inscription" => ("Inscription", 1, ligne.GetProperty("montant").GetInt64()),
                "Tenue scolaire" => ("Tenue", 1, ligne.GetProperty("montant").GetInt64()),
                "Cantine (trimestre)" => ("Cantine", 3, ligne.GetProperty("montant").GetInt64() * 3),
                "Frais d’examen" => ("Examen", 1, ligne.GetProperty("montant").GetInt64()),
                _ => ("Autre", 1, ligne.GetProperty("montant").GetInt64()),
            };
            frais.Insert(type == "Inscription" ? 0 : frais.Count, new { type, libelle, montant, nombreEcheances = echeances, obligatoire = ligne.GetProperty("obligatoire").GetBoolean() });
        }

        return frais;
    }
}
