namespace Evaluation.Domain.Notes;

public readonly record struct EvaluationId(Guid Value)
{
    public static EvaluationId Nouveau() => new(Guid.CreateVersion7());
}
