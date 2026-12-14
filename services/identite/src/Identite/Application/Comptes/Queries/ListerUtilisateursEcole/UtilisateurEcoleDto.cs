namespace Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

public sealed record UtilisateurEcoleDto(Guid Id, string Nom, string? Telephone, string? Email, bool Bloque, IReadOnlyList<RoleDto> Roles, bool Desactive = false);
