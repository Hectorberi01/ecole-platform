using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement.Commands.RapprocherMobileMoney;

internal sealed class RapprocherMobileMoneyHandler(
    IPasserelleMobileMoney passerelle,
    IPaiementRepository paiements,
    ConfirmationMobileMoney confirmation,
    IUtilisateurCourant courant) : ICommandHandler<RapprocherMobileMoneyCommand, Result<Rapprochement>>
{
    public async Task<Result<Rapprochement>> Handle(RapprocherMobileMoneyCommand request, CancellationToken cancellationToken)
    {
        int concordants = 0, confirmes = 0;
        var inconnus = new List<string>();
        foreach (var transaction in await passerelle.ReleveAsync(request.Jour, cancellationToken))
        {
            var paiement = await paiements.GetAsync(new PaiementId(transaction.Paiement), cancellationToken);
            if (paiement is null || paiement.TenantId != courant.RequireEcoleId() || paiement.MontantDebite.Amount != transaction.Montant)
            {
                inconnus.Add(transaction.ReferenceOperateur);
            }
            else if (paiement.Statut == StatutPaiement.Confirme)
            {
                concordants++;
            }
            else if ((await confirmation.ConfirmerAsync(paiement, transaction.ReferenceOperateur, cancellationToken)).IsSuccess)
            {
                confirmes++;
            }
            else
            {
                inconnus.Add(transaction.ReferenceOperateur);
            }
        }

        return new Rapprochement(concordants, confirmes, inconnus);
    }
}
