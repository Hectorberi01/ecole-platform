using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Commands.DeciderConge;

[Autoriser(Roles.Directeur)]
public sealed record DeciderCongeCommand(Guid CongeId, bool Accorde) : ICommand<Result>;
