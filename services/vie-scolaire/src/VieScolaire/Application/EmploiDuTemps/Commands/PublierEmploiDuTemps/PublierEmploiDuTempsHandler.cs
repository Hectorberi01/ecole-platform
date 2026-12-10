using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.EmploiDuTemps.Commands.PublierEmploiDuTemps;

internal sealed class PublierEmploiDuTempsHandler(IEmploiDuTempsRepository emplois, PlanificationSeances planification, TimeProvider temps)
    : ICommandHandler<PublierEmploiDuTempsCommand, Result>
{
    public async Task<Result> Handle(PublierEmploiDuTempsCommand request, CancellationToken cancellationToken)
    {
        var edt = await emplois.DeLaClasseAsync(request.ClasseId, request.AnneeScolaireId, cancellationToken);
        if (edt is null)
        {
            return Result.Failure(VieScolaireErrors.EmploiDuTempsIntrouvable);
        }

        var autres = (await emplois.PubliesAsync(cancellationToken)).Where(e => e.Id != edt.Id);
        var publication = edt.Publier(autres, temps);
        if (publication.IsFailure)
        {
            return publication;
        }

        // Appels possibles dès aujourd'hui : séances des 7 jours à venir (aujourd'hui compris), sans attendre la tâche du dimanche.
        var aujourdhui = DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime);
        await planification.PlanifierAsync(edt, aujourdhui, aujourdhui.AddDays(6), cancellationToken);
        return publication;
    }
}
