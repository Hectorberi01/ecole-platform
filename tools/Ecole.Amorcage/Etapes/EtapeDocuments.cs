using System.Text.Json;
using Ecole.Amorcage.Http;

namespace Ecole.Amorcage.Etapes;

/// <summary>Certificat de scolarité d'Ulrich Tossou, demandé et délivré par le secrétariat : visible de sa famille.</summary>
public sealed class EtapeDocuments : IEtape
{
    public string Nom => "Administratif : documents de la famille de démonstration";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        const string cle = "document:e408:certificat";
        if (c.Etat.Fait(cle))
        {
            return;
        }

        var secretaire = c.Compte(EtapeComptes.Secretaire, c.Calavi);
        try
        {
            var demande = await c.Api.PostAsync<Guid>("/api/administratif/v1/demandes-documents", new { eleveId = c.Etat.Requis("eleve:e408"), type = "CertificatScolarite" }, secretaire, ct);
            await c.Api.PostAsync<JsonElement>($"/api/administratif/v1/demandes-documents/{demande}/delivrance", null, secretaire, ct);
            c.Etat.Noter(cle, demande);
            c.Etat.Enregistrer();
            ContexteAmorcage.Journal("Certificat de scolarité délivré.");
        }
        catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 404 or 409 or 422)
        {
            ContexteAmorcage.Journal($"Certificat de scolarité : {e.Corps}");
        }
    }
}
