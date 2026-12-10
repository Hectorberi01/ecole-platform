using BuildingBlocks.Domain;
using Finance.Domain.Encaissement;

namespace Finance.Application.Abstractions;

/// <summary>Agrégateur Mobile Money (MTN, Moov, Celtiis). La confirmation arrive par webhook.</summary>
public interface IPasserelleMobileMoney
{
    Task<bool> DemanderPaiementAsync(PaiementId paiement, Operateur operateur, NumeroMobileMoney payeur, Money montant, CancellationToken cancellationToken);

    /// <summary>Transactions réussies du jour selon l'opérateur.</summary>
    Task<IReadOnlyList<TransactionOperateur>> ReleveAsync(DateOnly jour, CancellationToken cancellationToken);
}
