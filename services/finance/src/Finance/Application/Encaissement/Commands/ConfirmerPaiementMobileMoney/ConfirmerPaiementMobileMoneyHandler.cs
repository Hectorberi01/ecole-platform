using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;

internal sealed class ConfirmerPaiementMobileMoneyHandler(IPaiementRepository paiements, ConfirmationMobileMoney confirmation, TimeProvider temps)
    : ICommandHandler<ConfirmerPaiementMobileMoneyCommand, Result>
{
    public async Task<Result> Handle(ConfirmerPaiementMobileMoneyCommand request, CancellationToken cancellationToken)
    {
        var paiement = await paiements.GetAsync(new PaiementId(request.PaiementId), cancellationToken);
        if (paiement is null)
        {
            return Result.Failure(FinanceErrors.PaiementIntrouvable);
        }

        if (request.Reussi)
        {
            return await confirmation.ConfirmerAsync(paiement, request.ReferenceOperateur ?? string.Empty, cancellationToken);
        }

        return paiement.Statut == StatutPaiement.Echoue ? Result.Success() : paiement.Echouer(request.Raison ?? "Refusé par l'opérateur.", temps);
    }
}
