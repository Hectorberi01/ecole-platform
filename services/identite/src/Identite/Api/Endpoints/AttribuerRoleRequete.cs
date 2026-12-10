using Identite.Application.Echanges;

namespace Identite.Api.Endpoints;

public sealed record AttribuerRoleRequete(RoleUtilisateurDto Role, Guid? ClasseId = null);
