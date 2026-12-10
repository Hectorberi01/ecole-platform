using BuildingBlocks.Domain;

namespace Identite.Domain.Comptes;

public sealed record UtilisateurCree(UtilisateurId UtilisateurId, ModeConnexion ModeConnexion, string? Telephone, string? Email, DateTimeOffset OccurredAt) : IDomainEvent;
