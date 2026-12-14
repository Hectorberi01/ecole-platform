using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Tests.Application.Fakes;

public sealed class MoyensPaiementEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<MoyenPaiement, MoyenPaiementId>(u), IMoyenPaiementRepository
{
    public Task<IReadOnlyList<MoyenPaiement>> DeLEcoleAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<MoyenPaiement>>([.. Tous]);
}
