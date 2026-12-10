namespace Administratif.Application.Examens.Queries.ListeCandidats;

/// <summary>Moyenne et Admis nuls tant que le résultat n'est pas enregistré.</summary>
public sealed record CandidatDto(Guid CandidatureId, Guid EleveId, string? Serie, string Statut, bool? Admis, string? Mention);
