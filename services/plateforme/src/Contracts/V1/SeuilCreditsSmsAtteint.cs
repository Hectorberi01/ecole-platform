namespace Plateforme.Contracts.V1;

/// <summary>Topic credits-sms.</summary>
public sealed record SeuilCreditsSmsAtteint(Guid PortefeuilleId, Guid EcoleId, int Solde, DateTimeOffset AtteintLe);
