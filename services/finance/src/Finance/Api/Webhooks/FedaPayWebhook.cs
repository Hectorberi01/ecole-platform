using System.Text.Json;
using BuildingBlocks.Web.Api;
using BuildingBlocks.Web.Webhooks;
using Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;
using Finance.Infrastructure.Adapters.MobileMoney;

namespace Finance.Api.Webhooks;

/// <summary>
/// Événements FedaPay (hors JWT, signature X-FEDAPAY-SIGNATURE, secret MobileMoney:FedaPay:SecretWebhook).
/// transaction.approved confirme le paiement ; transaction.declined et transaction.canceled le font échouer ; le reste est ignoré.
/// </summary>
internal static class FedaPayWebhook
{
    public static void MapFedaPayWebhook(this RouteGroupBuilder api)
    {
        api.MapPost("/webhooks/fedapay", RecevoirAsync)
            .WithTags("Webhooks")
            .WithName("WebhookFedaPay")
            .Anonyme();
    }

    private static async Task<IResult> RecevoirAsync(HttpRequest requete, IConfiguration configuration, ITraitementsDifferes traitements, TimeProvider temps, CancellationToken ct)
    {
        using var tampon = new MemoryStream();
        await requete.Body.CopyToAsync(tampon, ct);
        var corps = tampon.ToArray();
        var secret = configuration[$"{PasserelleFedaPay.Section}:SecretWebhook"];
        if (string.IsNullOrEmpty(secret) || !SignatureFedaPay.EstValide(secret, corps, requete.Headers[SignatureFedaPay.EnTete], temps.GetUtcNow()))
        {
            return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Signature invalide.", extensions: Code("webhook.signature-invalide"));
        }

        string? evenement;
        JsonElement transaction;
        try
        {
            using var document = JsonDocument.Parse(corps);
            evenement = PasserelleFedaPay.Champ(document.RootElement, "name");
            transaction = document.RootElement.TryGetProperty("entity", out var entite) ? PasserelleFedaPay.Deballer(entite).Clone() : default;
        }
        catch (JsonException)
        {
            return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Notification illisible.", extensions: Code("webhook.notification-invalide"));
        }

        var reussi = evenement == "transaction.approved";
        if (!reussi && evenement is not ("transaction.declined" or "transaction.canceled"))
        {
            return Results.Ok();
        }

        // Transaction créée ailleurs (sans notre identifiant) : rien à confirmer ici.
        if (transaction.ValueKind != JsonValueKind.Object || PasserelleFedaPay.PaiementDe(transaction) is not { } paiement)
        {
            return Results.Ok();
        }

        var reference = PasserelleFedaPay.Champ(transaction, "reference") ?? PasserelleFedaPay.Champ(transaction, "id");
        var raison = reussi ? null : PasserelleFedaPay.Champ(transaction, "last_error_code") ?? $"FedaPay : {evenement}";
        traitements.PlanifierConfirmation($"mobile-money:fedapay:{paiement}", new ConfirmerPaiementMobileMoneyCommand(paiement, reussi, reussi ? reference : null, raison));
        return Results.Ok();
    }

    private static Dictionary<string, object?> Code(string code) => new(StringComparer.Ordinal) { ["code"] = code };
}
