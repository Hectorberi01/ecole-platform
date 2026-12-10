using Administratif.Application.Abstractions;
using Administratif.Domain.Examens;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.RetirerCandidat;

internal sealed class RetirerCandidatHandler(ICandidatureRepository candidatures) : ICommandHandler<RetirerCandidatCommand, Result>
{
    public async Task<Result> Handle(RetirerCandidatCommand request, CancellationToken cancellationToken)
    {
        var candidature = await candidatures.GetAsync(new CandidatureId(request.CandidatureId), cancellationToken);
        return candidature is null ? Result.Failure(AdministratifErrors.CandidatureIntrouvable) : candidature.Retirer();
    }
}
