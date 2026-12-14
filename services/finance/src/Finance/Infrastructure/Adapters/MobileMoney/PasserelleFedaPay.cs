using System.Globalization;
using System.Text.Json;
using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Infrastructure.Adapters.MobileMoney;

/// <summary>
/// FedaPay (MTN, Moov, Celtiis au Bénin). Section MobileMoney:FedaPay : Environnement (sandbox ou live), CleSecrete (secret),
/// UrlRetour (facultative), Modes:{Mtn|Moov|Celtiis} pour surcharger les modes de paiement.
/// Demande : transaction, jeton, puis envoi direct au téléphone du payeur. La confirmation arrive par /webhooks/fedapay.
/// </summary>
internal sealed class PasserelleFedaPay(HttpClient http, IConfiguration configuration) : IPasserelleMobileMoney
{
    public const string Section = "MobileMoney:FedaPay";

    /// <summary>Clé de custom_metadata qui porte l'identifiant du paiement (relue dans le webhook).</summary>
    public const string ClePaiement = "paiement_id";

    private static readonly Dictionary<Operateur, string> ModesParDefaut = new()
    {
        [Operateur.Mtn] = "mtn_open",
        [Operateur.Moov] = "moov",
        [Operateur.Celtiis] = "celtiis_bj",
    };

    public async Task<bool> DemanderPaiementAsync(PaiementId paiement, Operateur operateur, NumeroMobileMoney payeur, Money montant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payeur);
        var telephone = new { number = payeur.Valeur, country = "bj" };
        var creation = await EnvoyerAsync(HttpMethod.Post, "transactions", new
        {
            description = $"Frais de scolarité ({paiement.Value.ToString("N")[..8]})",
            amount = montant.Amount,
            currency = new { iso = montant.Currency },
            callback_url = configuration[$"{Section}:UrlRetour"],
            customer = new { phone_number = telephone },
            custom_metadata = new Dictionary<string, string> { [ClePaiement] = paiement.Value.ToString() },
        }, cancellationToken);
        if (creation is not { } transaction || Champ(transaction, "id") is not { } id)
        {
            return false;
        }

        if (await EnvoyerAsync(HttpMethod.Post, $"transactions/{id}/token", null, cancellationToken) is not { } jeton || Champ(jeton, "token") is not { } token)
        {
            return false;
        }

        var mode = configuration[$"{Section}:Modes:{operateur}"] ?? ModesParDefaut[operateur];
        return await EnvoyerAsync(HttpMethod.Post, $"transactions/{mode}", new { token, phone_number = telephone }, cancellationToken) is not null;
    }

    /// <summary>Transactions approuvées du jour, retrouvées par leur custom_metadata (pages de 100, les plus récentes d'abord).</summary>
    public async Task<IReadOnlyList<TransactionOperateur>> ReleveAsync(DateOnly jour, CancellationToken cancellationToken)
    {
        var releve = new List<TransactionOperateur>();
        for (var page = 1; page <= 20; page++)
        {
            var reponse = await EnvoyerAsync(HttpMethod.Get, $"transactions?per_page=100&page={page}", null, cancellationToken)
                ?? throw new HttpRequestException("FedaPay : relevé indisponible.");
            var lignes = Liste(reponse);
            foreach (var t in lignes)
            {
                if (Date(t, "approved_at") is { } approuve && DateOnly.FromDateTime(approuve.UtcDateTime) == jour
                    && Champ(t, "status") == "approved" && PaiementDe(t) is { } paiement)
                {
                    releve.Add(new TransactionOperateur(paiement, Champ(t, "reference") ?? Champ(t, "id")!, long.Parse(Champ(t, "amount") ?? "0", CultureInfo.InvariantCulture)));
                }
            }

            // Plus rien du jour demandé au-delà de cette page.
            if (lignes.Count < 100 || lignes.All(t => Date(t, "created_at") is { } cree && DateOnly.FromDateTime(cree.UtcDateTime) < jour))
            {
                break;
            }
        }

        return releve;
    }

    /// <summary>Identifiant du paiement porté par une transaction (custom_metadata), nul s'il manque.</summary>
    public static Guid? PaiementDe(JsonElement transaction) =>
        transaction.TryGetProperty("custom_metadata", out var meta) && meta.ValueKind == JsonValueKind.Object
            && meta.TryGetProperty(ClePaiement, out var valeur) && Guid.TryParse(valeur.ToString(), out var id) ? id : null;

    /// <summary>Champ texte ou nombre d'un objet FedaPay.</summary>
    public static string? Champ(JsonElement objet, string nom) =>
        objet.ValueKind == JsonValueKind.Object && objet.TryGetProperty(nom, out var v) && v.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
            ? v.ToString()
            : null;

    /// <summary>FedaPay enveloppe parfois l'objet (« v1/transaction ») : on le déballe.</summary>
    public static JsonElement Deballer(JsonElement racine)
    {
        if (racine.ValueKind == JsonValueKind.Object && !racine.TryGetProperty("id", out _) && !racine.TryGetProperty("token", out _))
        {
            foreach (var p in racine.EnumerateObject())
            {
                if (p.Name.StartsWith("v1/", StringComparison.Ordinal) && p.Value.ValueKind == JsonValueKind.Object)
                {
                    return p.Value;
                }
            }
        }

        return racine;
    }

    private static List<JsonElement> Liste(JsonElement racine)
    {
        if (racine.ValueKind == JsonValueKind.Array)
        {
            return [.. racine.EnumerateArray()];
        }

        foreach (var p in racine.EnumerateObject())
        {
            if (p.Value.ValueKind == JsonValueKind.Array)
            {
                return [.. p.Value.EnumerateArray()];
            }
        }

        return [];
    }

    private static DateTimeOffset? Date(JsonElement objet, string nom) =>
        DateTimeOffset.TryParse(Champ(objet, nom), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var d) ? d : null;

    private async Task<JsonElement?> EnvoyerAsync(HttpMethod methode, string chemin, object? corps, CancellationToken cancellationToken)
    {
        var environnement = configuration[$"{Section}:Environnement"] ?? "sandbox";
        var base_ = string.Equals(environnement, "live", StringComparison.OrdinalIgnoreCase) ? "https://api.fedapay.com/v1/" : "https://sandbox-api.fedapay.com/v1/";
        using var requete = new HttpRequestMessage(methode, new Uri(new Uri(base_), chemin));
        requete.Headers.Authorization = new("Bearer", configuration[$"{Section}:CleSecrete"]
            ?? throw new InvalidOperationException($"{Section}:CleSecrete est obligatoire."));
        if (corps is not null)
        {
            requete.Content = JsonContent.Create(corps);
        }

        using var reponse = await http.SendAsync(requete, cancellationToken);
        if (!reponse.IsSuccessStatusCode)
        {
            return null;
        }

        using var document = await JsonDocument.ParseAsync(await reponse.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        return Deballer(document.RootElement).Clone();
    }
}
