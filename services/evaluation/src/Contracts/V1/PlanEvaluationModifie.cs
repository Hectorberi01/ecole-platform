namespace Evaluation.Contracts.V1;

/// <summary>Topic plan-evaluation.</summary>
public sealed record PlanEvaluationModifie(Guid PlanEvaluationId, Guid AnneeScolaireId, string Niveau, string? Serie, DateTimeOffset ModifieLe);
