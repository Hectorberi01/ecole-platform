using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;
using Microsoft.EntityFrameworkCore;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class EvaluationRepository(EvaluationDbContext db) : IEvaluationRepository
{
    public void Add(EvaluationNotee evaluation) => db.Set<EvaluationNotee>().Add(evaluation);

    public Task<EvaluationNotee?> GetAsync(EvaluationId id, CancellationToken cancellationToken) =>
        db.Set<EvaluationNotee>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<EvaluationNotee>> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        await db.Set<EvaluationNotee>().Where(e => e.Classe == classe && e.Periode == periode).ToListAsync(cancellationToken);
}
