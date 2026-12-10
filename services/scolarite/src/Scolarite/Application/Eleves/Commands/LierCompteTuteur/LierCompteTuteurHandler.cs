using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.LierCompteTuteur;

internal sealed class LierCompteTuteurHandler(ITuteurRepository tuteurs) : ICommandHandler<LierCompteTuteurCommand, Result>
{
    public async Task<Result> Handle(LierCompteTuteurCommand request, CancellationToken cancellationToken)
    {
        var tuteur = await tuteurs.GetAsync(new TuteurId(request.TuteurId), cancellationToken);
        if (tuteur is null)
        {
            return Result.Failure(ScolariteErrors.TuteurIntrouvable);
        }

        tuteur.LierAuCompte(request.UtilisateurId);
        return Result.Success();
    }
}
