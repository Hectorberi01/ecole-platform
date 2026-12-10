namespace Evaluation.Contracts.V1;

/// <summary>Topic evaluation : nombre de notes enregistrées (les notes restent dans Evaluation).</summary>
public sealed record NotesSaisies(Guid EvaluationId, Guid ClasseId, string Matiere, Guid PeriodeId, int NombreNotes, DateTimeOffset SaisiesLe);
