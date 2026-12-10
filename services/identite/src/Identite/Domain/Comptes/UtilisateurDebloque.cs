using BuildingBlocks.Domain;

namespace Identite.Domain.Comptes;

public sealed record UtilisateurDebloque(UtilisateurId UtilisateurId, DateTimeOffset OccurredAt) : IDomainEvent;
