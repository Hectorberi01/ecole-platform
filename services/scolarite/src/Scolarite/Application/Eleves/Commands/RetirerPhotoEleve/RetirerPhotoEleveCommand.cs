using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.RetirerPhotoEleve;

[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record RetirerPhotoEleveCommand(Guid EleveId) : ICommand<Result>;
