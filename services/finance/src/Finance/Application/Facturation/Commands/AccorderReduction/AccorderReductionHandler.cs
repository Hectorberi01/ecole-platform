using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Facturation;

namespace Finance.Application.Facturation.Commands.AccorderReduction;

internal sealed class AccorderReductionHandler(IEcheancierRepository echeanciers, TimeProvider temps) : ICommandHandler<AccorderReductionCommand, Result>
{
    public async Task<Result> Handle(AccorderReductionCommand request, CancellationToken cancellationToken)
    {
        var echeancier = await echeanciers.GetAsync(new EcheancierId(request.EcheancierId), cancellationToken);
        return echeancier is null
            ? Result.Failure(FinanceErrors.EcheancierIntrouvable)
            : echeancier.AccorderReduction(request.Type.VersDomaine(), Money.FromXof(request.Montant), request.Motif, temps);
    }
}
