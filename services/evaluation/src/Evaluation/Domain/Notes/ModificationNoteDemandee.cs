using BuildingBlocks.Domain;

namespace Evaluation.Domain.Notes;

public sealed record ModificationNoteDemandee(DemandeModificationNoteId DemandeId, EvaluationId EvaluationId, Guid EleveId, Guid Demandeur, DateTimeOffset OccurredAt) : IDomainEvent;
