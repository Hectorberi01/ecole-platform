namespace Finance.Contracts.V1;

/// <summary>Topic paiement.</summary>
public sealed record PaiementEchoue(Guid PaiementId, Guid EleveId, string Raison, DateTimeOffset EchoueLe);
