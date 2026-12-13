using System.Text.Json;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Dossiers des élèves, tuteurs (comptes parents créés par Identité) et demandes d'inscription (secrétaire).</summary>
public sealed class EtapeEleves : IEtape
{
    private const string Base = "/api/scolarite/v1";

    public string Nom => "Scolarité : élèves, tuteurs et inscriptions";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var secretaire = c.Compte(EtapeComptes.Secretaire, c.Calavi);
        var inscriptions = c.Jeu.Scolarite.GetProperty("inscriptions").EnumerateArray().ToDictionary(i => JeuLauriers.Texte(i, "eleveId"), StringComparer.Ordinal);
        var n = 0;
        foreach (var eleve in c.Jeu.Scolarite.GetProperty("eleves").EnumerateArray())
        {
            var idDemo = JeuLauriers.Texte(eleve, "id");
            var tuteurs = eleve.GetProperty("tuteurs").EnumerateArray().ToList();
            var cleEleve = $"eleve:{idDemo}";
            if (c.Etat.Id(cleEleve) is null)
            {
                var cree = await c.Api.PostAsync<JsonElement>($"{Base}/eleves", new
                {
                    nom = JeuLauriers.Texte(eleve, "nom"),
                    prenoms = JeuLauriers.Texte(eleve, "prenoms"),
                    sexe = JeuLauriers.Texte(eleve, "sexe") == "F" ? "Feminin" : "Masculin",
                    dateNaissance = JeuLauriers.Date(eleve, "naissance"),
                    lieuNaissance = JeuLauriers.TexteOuNull(eleve, "lieu"),
                    telephoneTuteur = tuteurs.Count > 0 ? JeuLauriers.Texte(tuteurs[0], "telephone") : null,
                }, secretaire, ct);
                c.Etat.Noter(cleEleve, cree.GetProperty("id").GetGuid());
            }

            var eleveId = c.Etat.Requis(cleEleve);
            foreach (var tuteur in tuteurs)
            {
                var cleTuteur = $"tuteur:{idDemo}:{JeuLauriers.Texte(tuteur, "id")}";
                if (!c.Etat.Fait(cleTuteur))
                {
                    var (prenoms, nom) = Correspondances.Personne(JeuLauriers.Texte(tuteur, "nom"));
                    c.Etat.Noter(cleTuteur, await c.Api.PostAsync<Guid>($"{Base}/eleves/{eleveId}/tuteurs", new
                    {
                        nom,
                        prenoms,
                        telephone = JeuLauriers.Texte(tuteur, "telephone"),
                        lien = Correspondances.Lien(JeuLauriers.Texte(tuteur, "lien")),
                    }, secretaire, ct));
                }
            }

            if (inscriptions.TryGetValue(idDemo, out var inscription))
            {
                var cleInscription = $"inscription:{JeuLauriers.Texte(inscription, "id")}";
                if (!c.Etat.Fait(cleInscription))
                {
                    c.Etat.Noter(cleInscription, await c.Api.PostAsync<Guid>($"{Base}/inscriptions", new
                    {
                        eleveId,
                        classeId = c.Etat.Requis($"classe:{JeuLauriers.Texte(inscription, "classeId")}"),
                    }, secretaire, ct));
                }
            }

            if (++n % 50 == 0)
            {
                c.Etat.Enregistrer();
                ContexteAmorcage.Journal($"{n} élèves");
            }
        }

        ContexteAmorcage.Journal($"{n} élèves inscrits ou en attente.");
    }
}
