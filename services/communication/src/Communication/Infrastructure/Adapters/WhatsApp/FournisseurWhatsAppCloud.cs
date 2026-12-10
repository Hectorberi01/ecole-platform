using Communication.Application.Abstractions;
using Communication.Domain.Notifications;
using Communication.Infrastructure.Adapters.Sms;

namespace Communication.Infrastructure.Adapters.WhatsApp;

/// <summary>
/// WhatsApp Business Cloud API : POST graph.facebook.com/{Version}/{PhoneNumberId}/messages, message texte.
/// Section Communication:WhatsApp (PhoneNumberId, Jeton en secret, Version). Hors fenêtre de 24 h, Meta exige un modèle approuvé.
/// </summary>
internal sealed class FournisseurWhatsAppCloud(HttpClient http, IConfiguration configuration) : IFournisseurCanal
{
    public Canal Canal => Canal.WhatsApp;

    public async Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destinataire);
        var numero = configuration["Communication:WhatsApp:PhoneNumberId"];
        if (string.IsNullOrEmpty(numero) || destinataire.Telephone is null)
        {
            return new EnvoiFournisseur(false, "WhatsApp non configuré ou numéro absent.");
        }

        var version = configuration["Communication:WhatsApp:Version"] ?? "v21.0";
        using var requete = new HttpRequestMessage(HttpMethod.Post, $"https://graph.facebook.com/{version}/{numero}/messages")
        {
            Content = JsonContent.Create(new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["messaging_product"] = "whatsapp",
                ["to"] = destinataire.Telephone.TrimStart('+'),
                ["type"] = "text",
                ["text"] = new Dictionary<string, string>(StringComparer.Ordinal) { ["body"] = contenu },
            }),
        };
        requete.Headers.Authorization = new("Bearer", configuration["Communication:WhatsApp:Jeton"]);
        return await Http.EnvoyerAsync(http, requete, cancellationToken);
    }
}
