using BuildingBlocks.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Tests.Application.Fakes;

public sealed class PeriodesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<PeriodeDePaie, PeriodeDePaieId>(u), IPeriodeDePaieRepository
{
    public Task<PeriodeDePaie?> PourAsync(MoisPaie mois, CancellationToken cancellationToken) => Task.FromResult(Ou(p => p.Mois == mois).SingleOrDefault());
}
