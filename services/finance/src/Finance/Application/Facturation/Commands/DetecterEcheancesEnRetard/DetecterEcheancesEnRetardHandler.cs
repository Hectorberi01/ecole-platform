using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Facturation.Commands.DetecterEcheancesEnRetard;

internal sealed class DetecterEcheancesEnRetardHandler(IEcheancierRepository echeanciers, TimeProvider temps)
    : ICommandHandler<DetecterEcheancesEnRetardCommand, Result<int>>
{
    public async Task<Result<int>> Handle(DetecterEcheancesEnRetardCommand request, CancellationToken cancellationToken)
    {
        var aujourdhui = DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime);
        var total = 0;
        foreach (var echeancier in await echeanciers.AvecEcheancesDepasseesAsync(aujourdhui, cancellationToken))
        {
            total += echeancier.MarquerLesRetards(temps);
        }

        return total;
    }
}
