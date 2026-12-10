namespace Evaluation.Contracts.V1;

/// <summary>Topic evaluation : Communication prévient les parents le jour même. Type = Interrogation, Devoir ou Composition.</summary>
public sealed record NotesPubliees(Guid EvaluationId, Guid ClasseId, string Matiere, Guid PeriodeId, string Type, DateTimeOffset PublieesLe);
