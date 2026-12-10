namespace Finance.Contracts.V1;

/// <summary>Topic paiement : Mode = Especes ou MobileMoney ; Operateur = Mtn, Moov ou Celtiis.</summary>
public sealed record PaiementRecu(Guid PaiementId, Guid EcheancierId, Guid EleveId, long Montant, string Devise, string Mode, string? Operateur, string? ReferenceOperateur, string NumeroRecu, DateTimeOffset RecuLe);
