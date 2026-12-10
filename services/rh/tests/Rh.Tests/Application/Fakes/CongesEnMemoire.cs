using BuildingBlocks.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Tests.Application.Fakes;

public sealed class CongesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Conge, CongeId>(u), ICongeRepository
{
    public Task<IReadOnlyList<Conge>> AccordesAsync(EmployeId employe, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(c => c.Employe == employe && c.Statut == StatutConge.Accorde));
}
