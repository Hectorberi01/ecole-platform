namespace Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

public sealed record RoleDto(Guid AttributionId, string Role, Guid? ClasseId);
