using BuildingBlocks.Domain;

namespace Identite.Domain.Tenants;

public sealed record EcoleSuspendue(EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
