using Rh.Domain.Personnel;

namespace Rh.Application.Abstractions;

/// <summary>Dépôts de l'école courante.</summary>
public interface IEmployeRepository
{
    void Add(Employe employe);

    Task<Employe?> GetAsync(EmployeId id, CancellationToken cancellationToken);

    Task<Employe?> DuCompteAsync(Guid utilisateur, CancellationToken cancellationToken);

    Task<IReadOnlyList<Employe>> ActifsAsync(CancellationToken cancellationToken);
}
