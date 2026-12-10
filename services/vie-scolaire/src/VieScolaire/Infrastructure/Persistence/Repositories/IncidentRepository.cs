using Microsoft.EntityFrameworkCore;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Infrastructure.Persistence.Repositories;

internal sealed class IncidentRepository(VieScolaireDbContext db) : IIncidentRepository
{
    public void Add(Incident incident) => db.Set<Incident>().Add(incident);

    public Task<Incident?> GetAsync(IncidentId id, CancellationToken cancellationToken) => db.Set<Incident>().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
