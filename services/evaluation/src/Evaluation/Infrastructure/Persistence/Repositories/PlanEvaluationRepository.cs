using Evaluation.Application.Abstractions;
using Evaluation.Domain.Programme;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class PlanEvaluationRepository(EvaluationDbContext db) : IPlanEvaluationRepository
{
    public void Add(PlanEvaluation plan) => db.Set<PlanEvaluation>().Add(plan);

    public Task<PlanEvaluation?> PourAsync(Guid anneeScolaire, string niveau, string? serie, CancellationToken cancellationToken) =>
        db.Set<PlanEvaluation>().SingleOrDefaultAsync(p => p.AnneeScolaire == anneeScolaire && p.Niveau == niveau && p.Serie == serie, cancellationToken);
}
