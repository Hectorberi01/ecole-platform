using VieScolaire.Domain.Discipline;

namespace VieScolaire.Application.Abstractions;

public interface IIncidentRepository
{
    void Add(Incident incident);

    Task<Incident?> GetAsync(IncidentId id, CancellationToken cancellationToken);
}
