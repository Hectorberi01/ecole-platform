using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Infrastructure.Adapters.MobileMoney;

/// <summary>
/// Agrégateur Mobile Money par HTTP (un seul contrat pour MTN, Moov, Celtiis). Section MobileMoney:Agregateur :
/// Url, CleApi (secret), UrlNotification (webhook public de Finance). Contrat normalisé à adapter au prestataire retenu.
/// </summary>
internal sealed class PasserelleAgregateurHttp(HttpClient http, IConfiguration configuration) : IPasserelleMobileMoney
{
    public async Task<bool> DemanderPaiementAsync(PaiementId paiement, Operateur operateur, NumeroMobileMoney payeur, Money montant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payeur);
        var corps = new
        {
            Reference = paiement.Value,
            Operateur = operateur.ToString().ToLowerInvariant(),
            Payeur = payeur.Valeur,
            Montant = montant.Amount,
            Devise = montant.Currency,
            UrlNotification = $"{configuration["MobileMoney:Agregateur:UrlNotification"]?.TrimEnd('/')}/{operateur.ToString().ToLowerInvariant()}",
        };
        using var requete = Requete(HttpMethod.Post, "paiements");
        requete.Content = JsonContent.Create(corps);
        using var reponse = await http.SendAsync(requete, cancellationToken);
        return reponse.IsSuccessStatusCode;
    }

    public async Task<IReadOnlyList<TransactionOperateur>> ReleveAsync(DateOnly jour, CancellationToken cancellationToken)
    {
        using var requete = Requete(HttpMethod.Get, $"releves/{jour:yyyy-MM-dd}");
        using var reponse = await http.SendAsync(requete, cancellationToken);
        reponse.EnsureSuccessStatusCode();
        var lignes = await reponse.Content.ReadFromJsonAsync<List<LigneReleve>>(cancellationToken) ?? [];
        return lignes.Where(l => l.Reussie).Select(l => new TransactionOperateur(l.Reference, l.ReferenceOperateur, l.Montant)).ToList();
    }

    private HttpRequestMessage Requete(HttpMethod methode, string chemin)
    {
        var url = configuration["MobileMoney:Agregateur:Url"] ?? throw new InvalidOperationException("MobileMoney:Agregateur:Url est obligatoire.");
        var requete = new HttpRequestMessage(methode, new Uri(new Uri(url.TrimEnd('/') + "/"), chemin));
        requete.Headers.Authorization = new("Bearer", configuration["MobileMoney:Agregateur:CleApi"]);
        return requete;
    }

    private sealed record LigneReleve(Guid Reference, string ReferenceOperateur, long Montant, bool Reussie);
}
