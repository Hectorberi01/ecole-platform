using System.Collections.Concurrent;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Web.Webhooks;
using Finance.Application.Abstractions;
using Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;
using Finance.Domain.Encaissement;

namespace Finance.Infrastructure.Adapters.MobileMoney;

/// <summary>
/// Développement : accepte la demande puis confirme le paiement 3 s plus tard, comme le ferait le webhook.
/// Un numéro finissant par 99 simule un refus du payeur.
/// </summary>
internal sealed class SimulateurMobileMoney(ITraitementsDifferes traitements, TimeProvider temps) : IPasserelleMobileMoney
{
    private static readonly ConcurrentDictionary<Guid, (DateOnly Jour, TransactionOperateur Transaction)> Reussies = new();

    public Task<bool> DemanderPaiementAsync(PaiementId paiement, Operateur operateur, NumeroMobileMoney payeur, Money montant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payeur);
        var reussi = !payeur.Valeur.EndsWith("99", StringComparison.Ordinal);
        var reference = $"SIM-{operateur}-{paiement.Value.ToString("N")[..10]}".ToUpperInvariant();
        if (reussi)
        {
            Reussies[paiement.Value] = (DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime), new TransactionOperateur(paiement.Value, reference, montant.Amount));
        }

        traitements.Planifier($"mobile-money-simule:{paiement.Value}", async (services, jeton) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(3), jeton);
            await services.GetRequiredService<ISender>().Send(
                new ConfirmerPaiementMobileMoneyCommand(paiement.Value, reussi, reussi ? reference : null, reussi ? null : "Refusé par le payeur (simulé)."), jeton);
        });
        return Task.FromResult(true);
    }

    public Task<IReadOnlyList<TransactionOperateur>> ReleveAsync(DateOnly jour, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<TransactionOperateur>>(Reussies.Values.Where(r => r.Jour == jour).Select(r => r.Transaction).ToList());
}
