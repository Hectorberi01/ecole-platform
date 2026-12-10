using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Infrastructure.Adapters.Sms;

/// <summary>
/// Passerelle SMS HTTP générique (fournisseur local à choisir) : POST {Url} avec la clé en Bearer,
/// corps { destinataire, expediteur, message }, en-tête Idempotency-Key. Section Communication:Sms (Url, CleApi en secret, Expediteur).
/// </summary>
internal sealed class FournisseurSmsHttp(HttpClient http, IConfiguration configuration) : IFournisseurCanal
{
    public Canal Canal => Canal.Sms;

    public async Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destinataire);
        if (configuration["Communication:Sms:Url"] is not { Length: > 0 } url || destinataire.Telephone is null)
        {
            return new EnvoiFournisseur(false, "SMS non configuré ou numéro absent.");
        }

        using var requete = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(new { Destinataire = destinataire.Telephone, Expediteur = configuration["Communication:Sms:Expediteur"], Message = contenu }),
        };
        requete.Headers.Authorization = new("Bearer", configuration["Communication:Sms:CleApi"]);

        // Essai rejoué (reprise après panne) : le fournisseur qui gère la clé n'envoie pas deux fois.
        requete.Headers.Add("Idempotency-Key", cleIdempotence);
        return await Http.EnvoyerAsync(http, requete, cancellationToken);
    }
}
