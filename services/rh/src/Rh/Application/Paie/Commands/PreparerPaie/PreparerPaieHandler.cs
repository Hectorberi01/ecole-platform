using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Application.Paie.Commands.PreparerPaie;

internal sealed class PreparerPaieHandler(
    IEmployeRepository employes,
    IContratRepository contrats,
    IFeuilleDHeuresRepository feuilles,
    IPeriodeDePaieRepository periodes,
    IUtilisateurCourant courant) : ICommandHandler<PreparerPaieCommand, Result<int>>
{
    public async Task<Result<int>> Handle(PreparerPaieCommand request, CancellationToken cancellationToken)
    {
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var part = Pourcentage.Depuis(request.PlafondAvancePourcentage);
        if (mois.IsFailure || part.IsFailure)
        {
            return mois.IsFailure ? mois.Error : part.Error;
        }

        var periode = await periodes.PourAsync(mois.Value, cancellationToken);
        if (periode is null)
        {
            periode = PeriodeDePaie.Ouvrir(new EcoleId(courant.RequireEcoleId()), mois.Value, PlafondAvance.De(part.Value));
            periodes.Add(periode);
        }

        var ajoutes = 0;
        foreach (var employe in await employes.ActifsAsync(cancellationToken))
        {
            if (periode.Bulletins.Any(b => b.Employe == employe.Id) || await contrats.EnCoursAsync(employe.Id, cancellationToken) is not { } contrat)
            {
                continue;
            }

            var salaire = CalculateurPaie.SalaireDeBase(contrat, mois.Value, await feuilles.PourAsync(employe.Id, mois.Value, cancellationToken));
            var bulletin = salaire.IsSuccess ? periode.AjouterBulletin(employe.Id, salaire.Value) : Result.Failure(salaire.Error);
            if (bulletin.IsFailure)
            {
                return bulletin.Error;
            }

            ajoutes++;
        }

        return ajoutes;
    }
}
