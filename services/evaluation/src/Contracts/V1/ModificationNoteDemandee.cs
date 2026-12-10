namespace Evaluation.Contracts.V1;

/// <summary>Topic modification-note : le censeur est prévenu.</summary>
public sealed record ModificationNoteDemandee(Guid DemandeId, Guid EvaluationId, Guid EleveId, Guid DemandeurId, DateTimeOffset DemandeeLe);
