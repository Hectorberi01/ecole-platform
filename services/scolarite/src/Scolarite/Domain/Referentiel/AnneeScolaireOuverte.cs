using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

public sealed record AnneeScolaireOuverte(AnneeScolaireId AnneeScolaireId, Guid TenantId, string Libelle, DateOnly Debut, DateOnly Fin, IReadOnlyList<DateOnly> DebutsPeriodes, DateTimeOffset OccurredAt)
    : IDomainEvent;
