using BuildingBlocks.Domain;

namespace Identite.Domain.Tenants;

public sealed record EcoleReactivee(EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
