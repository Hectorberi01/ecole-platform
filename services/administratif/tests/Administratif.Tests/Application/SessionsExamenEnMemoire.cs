using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class SessionsExamenEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<SessionExamen, SessionExamenId>(u), ISessionExamenRepository
{
    public Task<IReadOnlyList<SessionExamen>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SessionExamen>>(Tous.OrderByDescending(s => s.Annee).ToList());
}
