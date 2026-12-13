namespace Finance.Application.Encaissement.Queries.ListerRecus;

/// <summary>Montant en XOF ; Poste nul pour un paiement Mobile Money.</summary>
public sealed record RecuDto(string Numero, DateTimeOffset EmisLe, Guid EleveId, long Montant, string Mode, string? Operateur, string? Poste, string? MotifAnnulation, IReadOnlyList<ImputationRecuDto> Imputations);
