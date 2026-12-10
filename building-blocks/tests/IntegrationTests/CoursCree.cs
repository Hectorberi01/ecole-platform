using BuildingBlocks.Domain;

namespace BuildingBlocks.IntegrationTests;

public sealed record CoursCree(Guid CoursId, string Nom, DateTimeOffset OccurredAt) : IDomainEvent;
