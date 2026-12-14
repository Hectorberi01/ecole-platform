using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Application.EmploiDuTemps.Commands.AnnulerSeance;

internal sealed class AnnulerSeanceHandler(ISeanceRepository seances, TimeProvider temps) : ICommandHandler<AnnulerSeanceCommand, Result>
{
    public async Task<Result> Handle(AnnulerSeanceCommand request, CancellationToken cancellationToken)
    {
        var seance = await seances.GetAsync(new SeanceId(request.SeanceId), cancellationToken);
        return seance is null ? Result.Failure(VieScolaireErrors.SeanceIntrouvable) : seance.Annuler(request.Motif, temps);
    }
}
