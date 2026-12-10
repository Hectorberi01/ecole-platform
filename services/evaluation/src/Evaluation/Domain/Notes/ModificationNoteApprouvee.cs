using BuildingBlocks.Domain;

namespace Evaluation.Domain.Notes;

public sealed record ModificationNoteApprouvee(DemandeModificationNoteId DemandeId, EvaluationId EvaluationId, Guid EleveId, Guid Approbateur, DateTimeOffset OccurredAt) : IDomainEvent;
