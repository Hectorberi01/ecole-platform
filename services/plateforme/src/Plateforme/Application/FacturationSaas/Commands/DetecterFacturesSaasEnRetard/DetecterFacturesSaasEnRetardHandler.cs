using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.FacturationSaas.Commands.DetecterFacturesSaasEnRetard;

internal sealed class DetecterFacturesSaasEnRetardHandler(IFactureSaasRepository factures, TimeProvider temps)
    : ICommandHandler<DetecterFacturesSaasEnRetardCommand, Result<int>>
{
    public async Task<Result<int>> Handle(DetecterFacturesSaasEnRetardCommand request, CancellationToken cancellationToken)
    {
        var enRetard = 0;
        foreach (var facture in await factures.EchuesAsync(request.Date, cancellationToken))
        {
            if (facture.MarquerEnRetard(temps).IsSuccess)
            {
                enRetard++;
            }
        }

        return enRetard;
    }
}
