using BuildingBlocks.Domain;

namespace Evaluation.Domain.Programme;

public sealed record PlanEvaluationModifie(PlanEvaluationId PlanEvaluationId, Guid AnneeScolaireId, string Niveau, string? Serie, DateTimeOffset OccurredAt) : IDomainEvent;
