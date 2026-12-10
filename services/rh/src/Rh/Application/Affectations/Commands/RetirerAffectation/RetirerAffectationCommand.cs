using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Affectations.Commands.RetirerAffectation;

[Autoriser(Roles.Censeur, Roles.Directeur)]
public sealed record RetirerAffectationCommand(Guid AffectationId) : ICommand<Result>;
