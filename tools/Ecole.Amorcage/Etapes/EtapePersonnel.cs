using System.Text.Json;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Employés de Calavi avec leur compte et leurs contrats (directeur), affectations des enseignants (censeur).</summary>
public sealed class EtapePersonnel : IEtape
{
    private const string Base = "/api/rh/v1";

    public string Nom => "RH : personnel, contrats et affectations";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var directeur = c.Compte(EtapeComptes.Directeur, c.Calavi);
        var existants = (await c.Api.GetAsync<JsonElement>($"{Base}/employes", directeur, ct)).EnumerateArray()
            .ToDictionary(e => $"{JeuLauriers.Texte(e, "prenoms")} {JeuLauriers.Texte(e, "nom")}", e => e.GetProperty("id").GetGuid(), StringComparer.Ordinal);

        foreach (var employe in c.Jeu.Rh.GetProperty("employes").EnumerateArray().Where(e => JeuLauriers.Texte(e, "statut") == "actif"))
        {
            await EmbaucherAsync(c, directeur, employe, existants, ct);
        }

        var censeur = c.Compte(EtapeComptes.Censeur, c.Calavi);
        var annee = c.Etat.Requis("annee:2026-2027");
        foreach (var classe in c.Jeu.Rh.GetProperty("affectations").EnumerateObject())
        {
            foreach (var matiere in classe.Value.EnumerateObject().Where(m => m.Value.ValueKind == JsonValueKind.String))
            {
                var cle = $"affectation:{classe.Name}:{matiere.Name}";
                if (c.Etat.Fait(cle))
                {
                    continue;
                }

                var id = await c.Api.PostAsync<Guid>($"{Base}/affectations", new
                {
                    employeId = c.Etat.Requis($"employe:{matiere.Value.GetString()}"),
                    classeId = c.Etat.Requis($"classe:{classe.Name}"),
                    matiere = Correspondances.Matiere(matiere.Name),
                    anneeScolaireId = annee,
                }, censeur, ct);
                c.Etat.Noter(cle, id);
            }
        }

        ContexteAmorcage.Journal("Personnel embauché et enseignants affectés.");
    }

    private static async Task EmbaucherAsync(ContexteAmorcage c, Session directeur, JsonElement employe, Dictionary<string, Guid> existants, CancellationToken ct)
    {
        var idDemo = JeuLauriers.Texte(employe, "id");
        var cle = $"employe:{idDemo}";
        if (c.Etat.Fait(cle))
        {
            return;
        }

        var nomComplet = JeuLauriers.Texte(employe, "nom");
        var (prenoms, nom) = Correspondances.Personne(nomComplet);
        var (poste, role) = Correspondances.Poste(JeuLauriers.Texte(employe, "poste"));
        if (!existants.TryGetValue($"{prenoms} {nom}", out var id))
        {
            id = await c.Api.PostAsync<Guid>($"{Base}/employes", new
            {
                nom,
                prenoms,
                poste,
                dateEmbauche = JeuLauriers.Date(employe, "embauche"),
                utilisateurId = role is null ? null : c.Etat.Id($"utilisateur:{EtapeComptes.EmailEmploye(employe)}"),
            }, directeur, ct);
        }

        foreach (var contrat in employe.GetProperty("contrats").EnumerateArray())
        {
            var vacation = JeuLauriers.Texte(contrat, "type") == "vacataire";
            var montant = contrat.GetProperty("salaire").GetInt64();
            try
            {
                await c.Api.PostAsync<Guid>($"{Base}/employes/{id}/contrats", new
                {
                    type = vacation ? "Vacataire" : "Titulaire",
                    debut = JeuLauriers.Date(contrat, "debut"),
                    fin = (DateOnly?)null,
                    salaireMensuel = vacation ? (long?)null : montant,
                    tauxHoraire = vacation ? montant : (long?)null,
                }, directeur, ct);
            }
            catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 409 or 422)
            {
                ContexteAmorcage.Journal($"Contrat {JeuLauriers.Texte(contrat, "id")} de {nomComplet} non créé : {e.Corps}");
            }
        }

        c.Etat.Noter(cle, id);
    }
}
