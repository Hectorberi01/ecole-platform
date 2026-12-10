using BuildingBlocks.Domain;

namespace Evaluation.Domain.ConseilDeClasse;

public sealed record DecisionConseilPrise(ConseilDeClasseId ConseilDeClasseId, Guid EleveId, TypeDecision Type, DateTimeOffset OccurredAt) : IDomainEvent;
