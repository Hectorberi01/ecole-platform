namespace Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

public sealed record EcheanceDto(Guid EcheancierId, string Libelle, long Montant, long Paye, DateOnly DateLimite, string Statut);
