namespace Finance.Application.Facturation.Queries.ListerEcheances;

/// <summary>Montants en XOF.</summary>
public sealed record EcheanceEleveDto(Guid EleveId, Guid EcheancierId, string Type, string Libelle, long Montant, long Paye, DateOnly DateLimite, string Statut);
