namespace Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

public sealed record SoldeEleveDto(Guid EleveId, long TotalDu, long Paye, long Reste, IReadOnlyList<EcheanceDto> Echeances);
