using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Contrats;

namespace Rh.Application.Contrats.Commands.TerminerContrat;

internal sealed class TerminerContratHandler(IContratRepository contrats, TimeProvider temps) : ICommandHandler<TerminerContratCommand, Result>
{
    public async Task<Result> Handle(TerminerContratCommand request, CancellationToken cancellationToken)
    {
        var contrat = await contrats.GetAsync(new ContratId(request.ContratId), cancellationToken);
        return contrat is null ? Result.Failure(RhErrors.ContratIntrouvable) : contrat.Terminer(request.Fin, temps);
    }
}
