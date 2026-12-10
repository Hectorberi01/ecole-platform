using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Autorisations.Commands.RetirerRole;

[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record RetirerRoleCommand(Guid UtilisateurId, Guid AttributionId) : ICommand<Result>;
