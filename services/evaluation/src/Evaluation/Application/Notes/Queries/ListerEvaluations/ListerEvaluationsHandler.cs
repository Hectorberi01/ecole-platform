using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Notes.Queries.ListerEvaluations;

internal sealed class ListerEvaluationsHandler(ILecteurEvaluation lecteur) : IQueryHandler<ListerEvaluationsQuery, Result<IReadOnlyList<EvaluationDto>>>
{
    public async Task<Result<IReadOnlyList<EvaluationDto>>> Handle(ListerEvaluationsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.EvaluationsAsync(request.PeriodeId, request.ClasseId, cancellationToken));
}
