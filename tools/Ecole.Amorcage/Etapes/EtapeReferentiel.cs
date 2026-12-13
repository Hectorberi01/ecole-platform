using System.Text.Json;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Année 2026-2027 en trimestres et classes de Calavi (directeur).</summary>
public sealed class EtapeReferentiel : IEtape
{
    private const string Base = "/api/scolarite/v1";

    public string Nom => "Scolarité : année scolaire et classes";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var directeur = c.Compte(EtapeComptes.Directeur, c.Calavi);
        var annee = c.Jeu.Scolarite.GetProperty("annees").EnumerateArray().Single(a => JeuLauriers.Texte(a, "statut") == "ouverte");

        var existantes = await c.Api.GetAsync<JsonElement>($"{Base}/annees-scolaires", directeur, ct);
        var ouverte = existantes.EnumerateArray().FirstOrDefault(a => JeuLauriers.Texte(a, "statut") == "Ouverte");
        if (ouverte.ValueKind == JsonValueKind.Undefined)
        {
            await c.Api.PostAsync<Guid>($"{Base}/annees-scolaires", new
            {
                debut = JeuLauriers.Date(annee, "debut"),
                fin = JeuLauriers.Date(annee, "fin"),
                typePeriode = "Trimestre",
                periodes = annee.GetProperty("periodes").EnumerateArray().Select(p => new { debut = JeuLauriers.Date(p, "debut"), fin = JeuLauriers.Date(p, "fin") }).ToList(),
            }, directeur, ct);
            existantes = await c.Api.GetAsync<JsonElement>($"{Base}/annees-scolaires", directeur, ct);
            ouverte = existantes.EnumerateArray().First(a => JeuLauriers.Texte(a, "statut") == "Ouverte");
        }

        var anneeId = ouverte.GetProperty("id").GetGuid();
        c.Etat.Noter("annee:2026-2027", anneeId);
        foreach (var periode in ouverte.GetProperty("periodes").EnumerateArray())
        {
            c.Etat.Noter($"periode:{periode.GetProperty("numero").GetInt32()}", periode.GetProperty("id").GetGuid());
        }

        var classes = (await c.Api.GetAsync<JsonElement>($"{Base}/classes?anneeScolaireId={anneeId}", directeur, ct))
            .EnumerateArray().ToDictionary(x => JeuLauriers.Texte(x, "nom"), x => x.GetProperty("id").GetGuid(), StringComparer.Ordinal);
        foreach (var classe in c.Jeu.Scolarite.GetProperty("classes").EnumerateArray())
        {
            var nom = JeuLauriers.Texte(classe, "nom");
            if (!classes.TryGetValue(nom, out var id))
            {
                id = await c.Api.PostAsync<Guid>($"{Base}/classes", new
                {
                    anneeScolaireId = anneeId,
                    niveau = Correspondances.Niveau(JeuLauriers.Texte(classe, "niveau")),
                    serie = JeuLauriers.TexteOuNull(classe, "serie"),
                    nom,
                    capacite = classe.GetProperty("capacite").GetInt32(),
                }, directeur, ct);
            }

            c.Etat.Noter($"classe:{JeuLauriers.Texte(classe, "id")}", id);
        }

        ContexteAmorcage.Journal($"Année {JeuLauriers.Texte(annee, "libelle")} et {classes.Count} classes existantes, jeu complété.");
    }
}
