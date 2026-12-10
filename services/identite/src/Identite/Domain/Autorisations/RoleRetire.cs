using BuildingBlocks.Domain;
using Identite.Domain.Comptes;

namespace Identite.Domain.Autorisations;

public sealed record RoleRetire(UtilisateurId UtilisateurId, AttributionDeRoleId AttributionId, Role Role, EcoleId? EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
