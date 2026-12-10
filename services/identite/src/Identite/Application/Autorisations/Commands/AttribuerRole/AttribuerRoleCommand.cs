using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Echanges;

namespace Identite.Application.Autorisations.Commands.AttribuerRole;

/// <summary>Rôle dans l'école courante, éventuellement limité à une classe. Renvoie l'identifiant de l'attribution.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record AttribuerRoleCommand(Guid UtilisateurId, RoleUtilisateurDto Role, Guid? ClasseId = null) : ICommand<Result<Guid>>;
