using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Application.CreditsSms.Commands.DebiterSms;

internal sealed class DebiterSmsHandler(IPortefeuilleSmsRepository portefeuilles, TimeProvider temps) : ICommandHandler<DebiterSmsCommand, Result>
{
    public async Task<Result> Handle(DebiterSmsCommand request, CancellationToken cancellationToken)
    {
        // Communication n'impute aux achats que ce que le portefeuille a crédité : un solde insuffisant ne signale qu'un écart, sans rejeter l'événement.
        var portefeuille = await portefeuilles.DeLEcoleAsync(new EcoleId(request.EcoleId), cancellationToken);
        if (portefeuille is null)
        {
            return Result.Success();
        }

        var debit = portefeuille.Debiter(request.Segments, request.NotificationId, temps);
        return debit.IsFailure && debit.Error == CreditsSmsErrors.SoldeInsuffisant ? Result.Success() : debit;
    }
}
