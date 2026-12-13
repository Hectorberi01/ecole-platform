namespace Evaluation.Application.Notes.Queries.ListerEvaluations;

/// <summary>Valeur nulle : élève absent ou note non saisie (Etat).</summary>
public sealed record NoteDto(Guid EleveId, decimal? Valeur, string Etat);
