using BuildingBlocks.Domain;

namespace Plateforme.Domain.Abonnements;

public sealed record AbonnementSuspendu(AbonnementId AbonnementId, EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
