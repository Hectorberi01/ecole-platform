using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.InscrireCandidat;

internal sealed class InscrireCandidatHandler(ISessionExamenRepository sessions, ICandidatureRepository candidatures, TimeProvider temps) : ICommandHandler<InscrireCandidatCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(InscrireCandidatCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(new SessionExamenId(request.SessionId), cancellationToken);
        if (session is null)
        {
            return AdministratifErrors.SessionIntrouvable;
        }

        var candidature = Candidature.Deposer(session, request.EleveId, request.Niveau, request.Serie, temps);
        if (candidature.IsFailure)
        {
            return candidature.Error;
        }

        candidatures.Add(candidature.Value);
        return candidature.Value.Id.Value;
    }
}
