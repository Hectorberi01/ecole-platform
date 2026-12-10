namespace Finance.Application.Encaissement.Queries.ObtenirPaiement;

/// <summary>Montant en XOF ; NumeroRecu une fois le paiement confirmé.</summary>
public sealed record PaiementDto(Guid Id, Guid EleveId, long Montant, string Mode, string Statut, string? Operateur, DateTimeOffset InitieLe, string? NumeroRecu);
