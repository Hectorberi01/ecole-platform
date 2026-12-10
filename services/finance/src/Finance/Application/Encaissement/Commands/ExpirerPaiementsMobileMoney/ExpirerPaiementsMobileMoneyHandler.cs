using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Encaissement.Commands.ExpirerPaiementsMobileMoney;

internal sealed class ExpirerPaiementsMobileMoneyHandler(IPaiementRepository paiements, TimeProvider temps)
    : ICommandHandler<ExpirerPaiementsMobileMoneyCommand, Result<int>>
{
    public const string Raison = "Paiement non confirmé par l'opérateur.";

    public async Task<Result<int>> Handle(ExpirerPaiementsMobileMoneyCommand request, CancellationToken cancellationToken)
    {
        var expires = 0;
        foreach (var paiement in await paiements.MobileMoneyEnAttenteAsync(request.InitiesAvant, cancellationToken))
        {
            if (paiement.Echouer(Raison, temps).IsSuccess)
            {
                expires++;
            }
        }

        return expires;
    }
}
