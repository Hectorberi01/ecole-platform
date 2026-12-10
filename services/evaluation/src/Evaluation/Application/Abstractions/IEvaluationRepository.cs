using Evaluation.Domain.Notes;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Application.Abstractions;

public interface IEvaluationRepository
{
    void Add(EvaluationNotee evaluation);

    Task<EvaluationNotee?> GetAsync(EvaluationId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<EvaluationNotee>> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken);
}
