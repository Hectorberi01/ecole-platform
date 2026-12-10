using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

public sealed record CapaciteClasseModifiee(ClasseId ClasseId, int AncienneCapacite, int NouvelleCapacite, DateTimeOffset OccurredAt) : IDomainEvent;
