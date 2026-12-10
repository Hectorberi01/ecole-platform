using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.CloreListeCandidats;

internal sealed class CloreListeCandidatsHandler(ISessionExamenRepository sessions, ICandidatureRepository candidatures, TimeProvider temps) : ICommandHandler<CloreListeCandidatsCommand, Result>
{
    public async Task<Result> Handle(CloreListeCandidatsCommand request, CancellationToken cancellationToken)
    {
        var id = new SessionExamenId(request.SessionId);
        var session = await sessions.GetAsync(id, cancellationToken);
        if (session is null)
        {
            return Result.Failure(AdministratifErrors.SessionIntrouvable);
        }

        var inscrites = await candidatures.DeLaSessionAsync(id, cancellationToken);
        return session.CloreLaListe(inscrites.ToList(), temps);
    }
}
