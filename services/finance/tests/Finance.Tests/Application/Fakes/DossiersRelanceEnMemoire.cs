using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Recouvrement;

namespace Finance.Tests.Application.Fakes;

public sealed class DossiersRelanceEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DossierRelance, DossierRelanceId>(u), IDossierRelanceRepository
{
    public Task<IReadOnlyList<DossierRelance>> OuvertsAsync(CancellationToken cancellationToken) => Task.FromResult(Ou(d => d.EstOuvert));
}
