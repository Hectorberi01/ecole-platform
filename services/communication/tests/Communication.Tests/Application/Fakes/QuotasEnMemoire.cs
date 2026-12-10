using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Quotas;

namespace Communication.Tests.Application.Fakes;

public sealed class QuotasEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<QuotaSms, QuotaSmsId>(u), IQuotaSmsRepository
{
    public Task<QuotaSms?> DeLEcoleAsync(CancellationToken cancellationToken) => Task.FromResult(Ou(_ => true).SingleOrDefault());
}
