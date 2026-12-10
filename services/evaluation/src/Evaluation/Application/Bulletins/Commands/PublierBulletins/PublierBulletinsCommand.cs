using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.PublierBulletins;

/// <summary>PDF de chaque bulletin validé, stocké, puis publié (parents prévenus).</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record PublierBulletinsCommand(Guid ClasseId, Guid PeriodeId) : ICommand<Result<int>>
{
    public const string Gabarit = "evaluation/bulletin";
}
