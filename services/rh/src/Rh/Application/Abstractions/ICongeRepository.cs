using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Application.Abstractions;

public interface ICongeRepository
{
    void Add(Conge conge);

    Task<Conge?> GetAsync(CongeId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Conge>> AccordesAsync(EmployeId employe, CancellationToken cancellationToken);
}
