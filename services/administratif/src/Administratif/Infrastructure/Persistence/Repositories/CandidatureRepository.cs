using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class CandidatureRepository(AdministratifDbContext db) : ICandidatureRepository
{
    public void Add(Candidature candidature) => db.Set<Candidature>().Add(candidature);

    public Task<Candidature?> GetAsync(CandidatureId id, CancellationToken cancellationToken) =>
        db.Set<Candidature>().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Candidature>> DeLaSessionAsync(SessionExamenId session, CancellationToken cancellationToken) =>
        await db.Set<Candidature>().Where(c => c.Session == session).ToListAsync(cancellationToken);
}
