namespace Evaluation.Application.Notes.Queries.ObtenirNotesEleve;

/// <summary>Valeur nulle : absent.</summary>
public sealed record NoteEleveDto(Guid EvaluationId, string Matiere, string Type, DateOnly Date, decimal? Valeur, int Bareme);
