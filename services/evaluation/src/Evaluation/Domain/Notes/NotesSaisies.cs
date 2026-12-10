using BuildingBlocks.Domain;

namespace Evaluation.Domain.Notes;

public sealed record NotesSaisies(EvaluationId EvaluationId, Guid ClasseId, string Matiere, Guid PeriodeId, int NombreNotes, DateTimeOffset OccurredAt) : IDomainEvent;
