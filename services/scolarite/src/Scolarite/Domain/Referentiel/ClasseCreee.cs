using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

public sealed record ClasseCreee(
    ClasseId ClasseId,
    Guid TenantId,
    AnneeScolaireId AnneeScolaireId,
    Niveau Niveau,
    Serie? Serie,
    string Nom,
    int Capacite,
    DateTimeOffset OccurredAt) : IDomainEvent;
