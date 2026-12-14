using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class SessionExamenRepository(AdministratifDbContext db) : ISessionExamenRepository
{
    public void Add(SessionExamen session) => db.Set<SessionExamen>().Add(session);

    public Task<SessionExamen?> GetAsync(SessionExamenId id, CancellationToken cancellationToken) =>
        db.Set<SessionExamen>().SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<SessionExamen>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        await db.Set<SessionExamen>().AsNoTracking().OrderByDescending(s => s.Annee).ToListAsync(cancellationToken);
}
