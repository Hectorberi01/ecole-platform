using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

public sealed record ClasseFermee(ClasseId ClasseId, DateTimeOffset OccurredAt) : IDomainEvent;
