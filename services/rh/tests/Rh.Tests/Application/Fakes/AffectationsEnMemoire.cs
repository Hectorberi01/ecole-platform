using BuildingBlocks.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Affectations;

namespace Rh.Tests.Application.Fakes;

public sealed class AffectationsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Affectation, AffectationId>(u), IAffectationRepository
{
    public Task<IReadOnlyList<Affectation>> DeLaClasseAsync(Guid classe, CancellationToken cancellationToken) => Task.FromResult(Ou(a => a.Classe == classe));
}
