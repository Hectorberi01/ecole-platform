using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.ValiderBulletins;

[Autoriser(Roles.Censeur)]
public sealed record ValiderBulletinsCommand(Guid ClasseId, Guid PeriodeId) : ICommand<Result<int>>;
