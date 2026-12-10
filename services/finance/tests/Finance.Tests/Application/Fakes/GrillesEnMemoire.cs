using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Tarification;

namespace Finance.Tests.Application.Fakes;

public sealed class GrillesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<GrilleTarifaire, GrilleTarifaireId>(u), IGrilleTarifaireRepository
{
    public Task<GrilleTarifaire?> PublieePourAsync(Guid anneeScolaire, string niveau, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(g => g.EstPubliee && g.AnneeScolaire == anneeScolaire && g.Niveau == niveau).SingleOrDefault());

    public Task<GrilleTarifaire?> BrouillonPourAsync(Guid anneeScolaire, string niveau, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(g => !g.EstPubliee && g.AnneeScolaire == anneeScolaire && g.Niveau == niveau).SingleOrDefault());
}
