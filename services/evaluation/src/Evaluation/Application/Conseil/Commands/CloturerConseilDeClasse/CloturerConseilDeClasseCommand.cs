using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Conseil.Commands.CloturerConseilDeClasse;

[Autoriser(Roles.Directeur)]
public sealed record CloturerConseilDeClasseCommand(Guid ClasseId, Guid PeriodeId) : ICommand<Result>;
