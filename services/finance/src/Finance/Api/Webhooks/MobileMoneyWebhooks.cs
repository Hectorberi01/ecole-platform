using System.Text.Json;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using BuildingBlocks.Web.Webhooks;
using Finance.Application.Echanges;
using Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;

namespace Finance.Api.Webhooks;

/// <summary>
/// Notification d'un opérateur Mobile Money : hors JWT, signature HMAC-SHA256 du corps (en-tête X-Signature)
/// avec le secret Webhooks:MobileMoney:{operateur}:Secret (variable d'environnement ou user-secrets, jamais versionné).
/// Réponse 200 immédiate ; la confirmation est traitée après la réponse.
/// </summary>
internal static class MobileMoneyWebhooks
{
    public const string EnTeteSignature = "X-Signature";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static void MapMobileMoneyWebhooks(this RouteGroupBuilder api)
    {
        api.MapPost("/webhooks/mobile-money/{operateur}", RecevoirAsync)
            .WithTags("Webhooks")
            .WithName("WebhookMobileMoney")
            .Anonyme();
    }

    private static async Task<IResult> RecevoirAsync(string operateur, HttpRequest requete, IConfiguration configuration, ITraitementsDifferes traitements, CancellationToken ct)
    {
        if (!Enum.TryParse<OperateurDto>(operateur, ignoreCase: true, out var connu))
        {
            return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Opérateur inconnu.", extensions: Code("webhook.operateur-inconnu"));
        }

        using var tampon = new MemoryStream();
        await requete.Body.CopyToAsync(tampon, ct);
        var corps = tampon.ToArray();
        var secret = configuration[$"Webhooks:MobileMoney:{connu}:Secret"];
        if (string.IsNullOrEmpty(secret) || !SignatureWebhook.EstValide(secret, corps, requete.Headers[EnTeteSignature]))
        {
            return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Signature invalide.", extensions: Code("webhook.signature-invalide"));
        }

        NotificationOperateur? notification;
        try
        {
            notification = JsonSerializer.Deserialize<NotificationOperateur>(corps, Json);
        }
        catch (JsonException)
        {
            notification = null;
        }

        if (notification is null || notification.PaiementId == Guid.Empty)
        {
            return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Notification illisible.", extensions: Code("webhook.notification-invalide"));
        }

        traitements.Planifier($"mobile-money:{connu}:{notification.PaiementId}", (services, jeton) =>
            services.GetRequiredService<ISender>().Send(
                new ConfirmerPaiementMobileMoneyCommand(notification.PaiementId, notification.Reussi, notification.ReferenceOperateur, notification.Raison), jeton));
        return Results.Ok();
    }

    private static Dictionary<string, object?> Code(string code) => new(StringComparer.Ordinal) { ["code"] = code };
}
