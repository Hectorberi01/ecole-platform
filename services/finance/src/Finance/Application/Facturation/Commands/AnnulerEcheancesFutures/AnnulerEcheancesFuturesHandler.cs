using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Facturation.Commands.AnnulerEcheancesFutures;

internal sealed class AnnulerEcheancesFuturesHandler(IEcheancierRepository echeanciers, TimeProvider temps) : ICommandHandler<AnnulerEcheancesFuturesCommand, Result>
{
    public async Task<Result> Handle(AnnulerEcheancesFuturesCommand request, CancellationToken cancellationToken)
    {
        foreach (var echeancier in await echeanciers.DeLEleveAsync(request.EleveId, cancellationToken))
        {
            echeancier.AnnulerEcheancesFutures(request.Depart, temps);
        }

        return Result.Success();
    }
}
