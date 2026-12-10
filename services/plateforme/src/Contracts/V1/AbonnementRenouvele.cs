namespace Plateforme.Contracts.V1;

/// <summary>Topic abonnement.</summary>
public sealed record AbonnementRenouvele(Guid AbonnementId, Guid EcoleId, DateOnly Debut, DateOnly Fin, DateTimeOffset RenouveleLe, int? QuotaSmsMensuel = null);
