using BuildingBlocks.Domain;

namespace Identite.Domain.Comptes;

public sealed record UtilisateurBloque(UtilisateurId UtilisateurId, DateTimeOffset OccurredAt) : IDomainEvent;
