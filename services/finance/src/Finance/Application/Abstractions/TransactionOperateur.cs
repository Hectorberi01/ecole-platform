namespace Finance.Application.Abstractions;

/// <summary>Paiement : identifiant envoyé à la passerelle comme référence marchande.</summary>
public sealed record TransactionOperateur(Guid Paiement, string ReferenceOperateur, long Montant);
