namespace Evaluation.Contracts.V1;

/// <summary>Topic modification-note.</summary>
public sealed record ModificationNoteApprouvee(Guid DemandeId, Guid EvaluationId, Guid EleveId, Guid ApprobateurId, DateTimeOffset ApprouveeLe);
