using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Application.Abstractions;

public interface IFeuilleDHeuresRepository
{
    void Add(FeuilleDHeures feuille);

    Task<FeuilleDHeures?> GetAsync(FeuilleDHeuresId id, CancellationToken cancellationToken);

    Task<FeuilleDHeures?> PourAsync(EmployeId employe, MoisPaie mois, CancellationToken cancellationToken);

    /// <summary>Feuilles du mois encore en brouillon.</summary>
    Task<IReadOnlyList<FeuilleDHeures>> BrouillonsAsync(MoisPaie mois, CancellationToken cancellationToken);
}
