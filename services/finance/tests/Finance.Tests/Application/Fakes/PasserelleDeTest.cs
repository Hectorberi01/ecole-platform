using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Tests.Application.Fakes;

public sealed class PasserelleDeTest : IPasserelleMobileMoney
{
    public List<PaiementId> Demandes { get; } = [];

    public List<Money> Montants { get; } = [];

    public List<TransactionOperateur> Releve { get; } = [];

    public Task<bool> DemanderPaiementAsync(PaiementId paiement, Operateur operateur, NumeroMobileMoney payeur, Money montant, CancellationToken cancellationToken)
    {
        Demandes.Add(paiement);
        Montants.Add(montant);
        return Task.FromResult(true);
    }

    public Task<IReadOnlyList<TransactionOperateur>> ReleveAsync(DateOnly jour, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<TransactionOperateur>>(Releve);
}
