namespace Administratif.Contracts.V1;

/// <summary>Topic examen.</summary>
public sealed record ResultatExamenEnregistre(Guid CandidatureId, Guid SessionExamenId, Guid EleveId, bool Admis, string? Mention);
