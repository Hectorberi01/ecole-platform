using Identite.Domain.Sessions;

namespace Identite.Application.Abstractions;

public interface ISessionRepository
{
    void Add(Session session);

    Task<Session?> GetAsync(SessionId id, CancellationToken cancellationToken);
}
