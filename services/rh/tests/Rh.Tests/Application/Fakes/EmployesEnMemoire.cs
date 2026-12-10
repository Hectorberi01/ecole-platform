using BuildingBlocks.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Personnel;

namespace Rh.Tests.Application.Fakes;

public sealed class EmployesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Employe, EmployeId>(u), IEmployeRepository
{
    public Task<Employe?> DuCompteAsync(Guid utilisateur, CancellationToken cancellationToken) => Task.FromResult(Ou(e => e.Utilisateur == utilisateur).SingleOrDefault());

    public Task<IReadOnlyList<Employe>> ActifsAsync(CancellationToken cancellationToken) => Task.FromResult(Ou(e => e.EstActif));
}
