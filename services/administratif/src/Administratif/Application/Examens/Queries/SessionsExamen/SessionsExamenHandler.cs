using Administratif.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Queries.SessionsExamen;

internal sealed class SessionsExamenHandler(ISessionExamenRepository sessions) : IQueryHandler<SessionsExamenQuery, Result<IReadOnlyList<SessionExamenDto>>>
{
    public async Task<Result<IReadOnlyList<SessionExamenDto>>> Handle(SessionsExamenQuery request, CancellationToken cancellationToken) =>
        (await sessions.DeLEcoleAsync(cancellationToken))
            .Select(s => new SessionExamenDto(s.Id.Value, s.Type.ToString(), s.Annee, s.DateLimite.Valeur, s.ListeClose))
            .ToList();
}
