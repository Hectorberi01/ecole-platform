using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Application.Presences.Commands.SignalerRetard;

internal sealed class SignalerRetardHandler(ISeanceRepository seances, IAbsenceRepository absences, TimeProvider temps) : ICommandHandler<SignalerRetardCommand, Result>
{
    public async Task<Result> Handle(SignalerRetardCommand request, CancellationToken cancellationToken)
    {
        var seance = await seances.GetAsync(new SeanceId(request.SeanceId), cancellationToken);
        if (seance is null)
        {
            return Result.Failure(VieScolaireErrors.SeanceIntrouvable);
        }

        var signalement = seance.SignalerRetard(request.EleveId, request.MinutesRetard, temps);
        if (signalement.IsFailure)
        {
            return signalement;
        }

        var absence = await absences.DeLaSeanceAsync(seance.Id, request.EleveId, cancellationToken);
        return absence is null ? Result.Success() : absence.ConvertirEnRetard(temps);
    }
}
