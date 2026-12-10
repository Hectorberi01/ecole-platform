using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

public sealed record AnneeScolaireCloturee(AnneeScolaireId AnneeScolaireId, Guid TenantId, DateTimeOffset OccurredAt) : IDomainEvent;
