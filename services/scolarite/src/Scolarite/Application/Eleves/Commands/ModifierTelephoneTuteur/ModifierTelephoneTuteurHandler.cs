using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.ModifierTelephoneTuteur;

internal sealed class ModifierTelephoneTuteurHandler(ITuteurRepository tuteurs, TimeProvider temps) : ICommandHandler<ModifierTelephoneTuteurCommand, Result>
{
    public async Task<Result> Handle(ModifierTelephoneTuteurCommand request, CancellationToken cancellationToken)
    {
        var tuteur = await tuteurs.GetAsync(new TuteurId(request.TuteurId), cancellationToken);
        if (tuteur is null)
        {
            return Result.Failure(ScolariteErrors.TuteurIntrouvable);
        }

        var telephone = Telephone.Depuis(request.Telephone);
        if (telephone.IsFailure)
        {
            return Result.Failure(telephone.Error);
        }

        if (await tuteurs.ParTelephoneAsync(telephone.Value, cancellationToken) is { } autre && autre.Id != tuteur.Id)
        {
            return Result.Failure(TuteurErrors.TelephoneDejaUtilise);
        }

        return tuteur.ChangerTelephone(telephone.Value, temps);
    }
}
