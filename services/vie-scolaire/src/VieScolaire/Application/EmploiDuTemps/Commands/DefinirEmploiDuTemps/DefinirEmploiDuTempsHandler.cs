using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using VieScolaire.Application.Abstractions;
using VieScolaire.Application.Echanges;
using VieScolaire.Domain.EmploiDuTemps;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;

internal sealed class DefinirEmploiDuTempsHandler(IEmploiDuTempsRepository emplois, IUtilisateurCourant courant)
    : ICommandHandler<DefinirEmploiDuTempsCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DefinirEmploiDuTempsCommand request, CancellationToken cancellationToken)
    {
        var edt = await emplois.DeLaClasseAsync(request.ClasseId, request.AnneeScolaireId, cancellationToken);
        if (edt is null)
        {
            edt = Edt.Creer(new EcoleId(courant.RequireEcoleId()), request.ClasseId, request.AnneeScolaireId);
            emplois.Add(edt);
        }

        foreach (var creneau in request.Creneaux)
        {
            var horaire = CreneauHoraire.Depuis(creneau.Debut, creneau.Fin);
            Salle? salle = null;
            if (creneau.Salle is not null)
            {
                var lue = Salle.Depuis(creneau.Salle);
                if (lue.IsFailure)
                {
                    return lue.Error;
                }

                salle = lue.Value;
            }

            var ajout = horaire.IsSuccess
                ? edt.AjouterCreneau(creneau.Jour.VersDomaine(), horaire.Value, creneau.Matiere, creneau.Enseignant, salle)
                : Result.Failure<CreneauId>(horaire.Error);
            if (ajout.IsFailure)
            {
                return ajout.Error;
            }
        }

        return edt.Id.Value;
    }
}
