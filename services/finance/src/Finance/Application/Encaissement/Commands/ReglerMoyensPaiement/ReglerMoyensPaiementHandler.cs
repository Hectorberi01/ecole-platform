using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement.Commands.ReglerMoyensPaiement;

internal sealed class ReglerMoyensPaiementHandler(IMoyenPaiementRepository moyens, IUtilisateurCourant courant) : ICommandHandler<ReglerMoyensPaiementCommand, Result>
{
    public async Task<Result> Handle(ReglerMoyensPaiementCommand request, CancellationToken cancellationToken)
    {
        var regles = await moyens.DeLEcoleAsync(cancellationToken);
        foreach (var saisie in request.Moyens)
        {
            var operateur = saisie.Operateur.VersDomaine();
            var moyen = regles.SingleOrDefault(m => m.Operateur == operateur);
            if (moyen is null)
            {
                moyen = MoyenPaiement.ParDefaut(new EcoleId(courant.RequireEcoleId()), operateur);
                moyens.Add(moyen);
            }

            var reglage = moyen.Regler(saisie.OuvertParents, saisie.OuvertCaisse, saisie.TauxFrais, saisie.FraisAuParent);
            if (reglage.IsFailure)
            {
                return reglage;
            }
        }

        return Result.Success();
    }
}
