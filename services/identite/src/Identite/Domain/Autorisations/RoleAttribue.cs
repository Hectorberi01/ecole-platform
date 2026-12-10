using BuildingBlocks.Domain;
using Identite.Domain.Comptes;

namespace Identite.Domain.Autorisations;

public sealed record RoleAttribue(UtilisateurId UtilisateurId, AttributionDeRoleId AttributionId, Role Role, EcoleId? EcoleId, Guid? ClasseId, DateTimeOffset OccurredAt) : IDomainEvent;
