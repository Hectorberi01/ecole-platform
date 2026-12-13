using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Notes.Queries.ListerDemandesModification;

internal sealed class ListerDemandesModificationHandler(ILecteurEvaluation lecteur) : IQueryHandler<ListerDemandesModificationQuery, Result<IReadOnlyList<DemandeModificationDto>>>
{
    public async Task<Result<IReadOnlyList<DemandeModificationDto>>> Handle(ListerDemandesModificationQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.DemandesAsync(cancellationToken));
}
