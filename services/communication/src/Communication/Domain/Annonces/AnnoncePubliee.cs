using BuildingBlocks.Domain;

namespace Communication.Domain.Annonces;

public sealed record AnnoncePubliee(AnnonceId AnnonceId, Guid TenantId, TypeCible Cible, DateTimeOffset OccurredAt) : IDomainEvent;
