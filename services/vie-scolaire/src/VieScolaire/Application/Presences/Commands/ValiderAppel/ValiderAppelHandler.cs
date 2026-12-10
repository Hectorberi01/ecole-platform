using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Application.Echanges;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Application.Presences.Commands.ValiderAppel;

internal sealed class ValiderAppelHandler(ISeanceRepository seances, IAbsenceRepository absences, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<ValiderAppelCommand, Result>
{
    public async Task<Result> Handle(ValiderAppelCommand request, CancellationToken cancellationToken)
    {
        var seance = await seances.GetAsync(new SeanceId(request.SeanceId), cancellationToken);
        if (seance is null)
        {
            return Result.Failure(VieScolaireErrors.SeanceIntrouvable);
        }

        var appel = seance.FaireAppel(courant.RequireId(), request.Presences.Select(p => (p.EleveId, p.Etat.VersDomaine(), p.MinutesRetard)).ToList(), temps);
        var validation = appel.IsSuccess ? seance.ValiderAppel(temps) : appel;
        var effectuee = validation.IsSuccess ? seance.Effectuer(temps) : validation;
        if (effectuee.IsFailure)
        {
            return effectuee;
        }

        foreach (var absence in Absence.DepuisAppel(seance, temps))
        {
            absences.Add(absence);
        }

        return Result.Success();
    }
}
