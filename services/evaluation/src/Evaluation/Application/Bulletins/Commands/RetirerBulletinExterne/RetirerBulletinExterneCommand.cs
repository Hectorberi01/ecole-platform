using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.RetirerBulletinExterne;

/// <summary>Retire un bulletin saisi par erreur ; ceux reçus avec un transfert restent.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire)]
public sealed record RetirerBulletinExterneCommand(Guid EleveId, Guid BulletinId) : ICommand<Result>;
