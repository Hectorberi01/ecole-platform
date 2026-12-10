namespace Evaluation.Domain.Programme;

public readonly record struct PlanEvaluationId(Guid Value)
{
    public static PlanEvaluationId Nouveau() => new(Guid.CreateVersion7());
}
