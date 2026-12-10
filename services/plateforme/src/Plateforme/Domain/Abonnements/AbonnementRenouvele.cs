using BuildingBlocks.Domain;

namespace Plateforme.Domain.Abonnements;

public sealed record AbonnementRenouvele(AbonnementId AbonnementId, EcoleId EcoleId, DateOnly Debut, DateOnly Fin, int QuotaSmsMensuel, DateTimeOffset OccurredAt) : IDomainEvent;
