using BuildingBlocks.Domain;

namespace VieScolaire.Domain.Discipline;

public sealed record SanctionPrononcee(SanctionId SanctionId, Guid EleveId, TypeSanction Type, DateOnly Debut, DateTimeOffset OccurredAt) : IDomainEvent;
