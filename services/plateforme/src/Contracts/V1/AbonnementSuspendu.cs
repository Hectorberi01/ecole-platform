namespace Plateforme.Contracts.V1;

/// <summary>Topic abonnement.</summary>
public sealed record AbonnementSuspendu(Guid AbonnementId, Guid EcoleId, DateTimeOffset SuspenduLe);
