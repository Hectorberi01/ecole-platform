using Administratif.Domain.Examens;

namespace Administratif.Application.Abstractions;

public interface ISessionExamenRepository
{
    void Add(SessionExamen session);

    Task<SessionExamen?> GetAsync(SessionExamenId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<SessionExamen>> DeLEcoleAsync(CancellationToken cancellationToken);
}
