using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Support.Commands.RevoquerAcces;

[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record RevoquerAccesCommand(Guid AccesId) : ICommand<Result>;
