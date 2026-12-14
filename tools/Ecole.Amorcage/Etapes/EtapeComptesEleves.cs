using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Comptes élèves de Calavi, créés par le secrétariat (connexion par téléphone et code SMS).</summary>
public sealed class EtapeComptesEleves : IEtape
{
    /// <summary>Ulrich Tossou (3e A), fils de la famille de démonstration.</summary>
    public static readonly IReadOnlyList<(string IdDemo, string Telephone)> Eleves = [("e408", "+229 01 40 00 00 01")];

    public string Nom => "Comptes élèves";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var secretaire = c.Compte(EtapeComptes.Secretaire, c.Calavi);
        var fiches = c.Jeu.Scolarite.GetProperty("eleves").EnumerateArray().ToDictionary(e => JeuLauriers.Texte(e, "id"), StringComparer.Ordinal);
        foreach (var (idDemo, telephone) in Eleves)
        {
            var cle = $"compte-eleve:{idDemo}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var fiche = fiches[idDemo];
            var id = await c.Api.PostAsync<Guid>("/api/identite/v1/utilisateurs/eleves", new
            {
                eleveId = c.Etat.Requis($"eleve:{idDemo}"),
                classeId = c.Etat.Requis($"classe:{JeuLauriers.Texte(fiche, "classeId")}"),
                nom = $"{JeuLauriers.Texte(fiche, "prenoms")} {JeuLauriers.Texte(fiche, "nom")}",
                telephone,
            }, secretaire, ct);
            c.Etat.Noter(cle, id);
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal($"{Eleves.Count} compte(s) élève.");
    }
}
