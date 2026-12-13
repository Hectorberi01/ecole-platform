namespace Evaluation.Application.Notes.Queries.ListerEvaluations;

/// <summary>EnseignantId : compte de l'enseignant ; Matiere : code commun (MATH, FRA...).</summary>
public sealed record EvaluationDto(Guid Id, Guid ClasseId, string Matiere, Guid PeriodeId, string Type, DateOnly Date, int Bareme, Guid EnseignantId, bool Publiee, bool Verrouillee, IReadOnlyList<NoteDto> Notes);
