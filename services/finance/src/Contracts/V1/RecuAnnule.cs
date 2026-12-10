namespace Finance.Contracts.V1;

/// <summary>Topic paiement : contre-écriture, le reçu reste visible.</summary>
public sealed record RecuAnnule(Guid PaiementId, Guid EleveId, string NumeroRecu, long Montant, string Devise, string Mode, DateTimeOffset AnnuleLe);
