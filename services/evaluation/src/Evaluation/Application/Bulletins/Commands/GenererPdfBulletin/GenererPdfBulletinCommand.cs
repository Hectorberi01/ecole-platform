using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.GenererPdfBulletin;

/// <summary>Interne (BulletinPublie, après le commit) : PDF du bulletin à sa clé définitive. Idempotente : un fichier présent n'est pas réécrit.</summary>
[Autoriser(Systeme = true)]
public sealed record GenererPdfBulletinCommand(Guid BulletinId) : ICommand<Result>;
