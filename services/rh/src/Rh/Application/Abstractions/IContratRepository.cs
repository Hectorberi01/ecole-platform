using Rh.Domain.Contrats;
using Rh.Domain.Personnel;

namespace Rh.Application.Abstractions;

public interface IContratRepository
{
    void Add(Contrat contrat);

    Task<Contrat?> GetAsync(ContratId id, CancellationToken cancellationToken);

    Task<Contrat?> EnCoursAsync(EmployeId employe, CancellationToken cancellationToken);
}
