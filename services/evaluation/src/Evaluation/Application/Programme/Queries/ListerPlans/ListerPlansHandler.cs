using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Programme.Queries.ListerPlans;

internal sealed class ListerPlansHandler(ILecteurEvaluation lecteur) : IQueryHandler<ListerPlansQuery, Result<IReadOnlyList<PlanDto>>>
{
    public async Task<Result<IReadOnlyList<PlanDto>>> Handle(ListerPlansQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.PlansAsync(request.AnneeScolaireId, cancellationToken));
}
