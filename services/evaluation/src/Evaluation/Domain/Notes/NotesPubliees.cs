using BuildingBlocks.Domain;

namespace Evaluation.Domain.Notes;

public sealed record NotesPubliees(EvaluationId EvaluationId, Guid ClasseId, string Matiere, Guid PeriodeId, TypeEvaluation Type, DateTimeOffset OccurredAt) : IDomainEvent;
