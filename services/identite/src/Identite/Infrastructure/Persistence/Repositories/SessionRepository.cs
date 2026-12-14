using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Identite.Infrastructure.Persistence.Repositories;

internal sealed class SessionRepository(IdentiteDbContext db) : ISessionRepository
{
    public void Add(Session session) => db.Set<Session>().Add(session);

    public Task<Session?> GetAsync(SessionId id, CancellationToken cancellationToken) => db.Set<Session>().SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Session>> ActivesDeLUtilisateurAsync(UtilisateurId utilisateur, CancellationToken cancellationToken) =>
        await db.Set<Session>().Where(s => s.Utilisateur == utilisateur && s.Statut == StatutSession.Active).ToListAsync(cancellationToken);
}
