using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Conseil.Queries.ListerConseils;

internal sealed class ListerConseilsHandler(ILecteurEvaluation lecteur) : IQueryHandler<ListerConseilsQuery, Result<IReadOnlyList<ConseilDto>>>
{
    public async Task<Result<IReadOnlyList<ConseilDto>>> Handle(ListerConseilsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.ConseilsAsync(request.PeriodeId, cancellationToken));
}
