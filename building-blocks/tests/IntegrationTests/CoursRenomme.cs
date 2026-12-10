using BuildingBlocks.Domain;

namespace BuildingBlocks.IntegrationTests;

public sealed record CoursRenomme(Guid CoursId, string Nom, DateTimeOffset OccurredAt) : IDomainEvent;
