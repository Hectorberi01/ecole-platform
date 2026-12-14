using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Application.Temps.Commands.SoumettreMaFeuille;

internal sealed class SoumettreMaFeuilleHandler(IEmployeRepository employes, IFeuilleDHeuresRepository feuilles, IUtilisateurCourant courant)
    : ICommandHandler<SoumettreMaFeuilleCommand, Result>
{
    public async Task<Result> Handle(SoumettreMaFeuilleCommand request, CancellationToken cancellationToken)
    {
        var employe = await employes.DuCompteAsync(courant.RequireId(), cancellationToken);
        if (employe is null)
        {
            return Result.Failure(RhErrors.PasDeCompte);
        }

        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var feuille = mois.IsSuccess ? await feuilles.PourAsync(employe.Id, mois.Value, cancellationToken) : null;
        return feuille is null ? Result.Failure(RhErrors.FeuilleIntrouvable) : feuille.Soumettre();
    }
}
