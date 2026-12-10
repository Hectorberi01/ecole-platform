using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.EmploiDuTemps.Commands.GenererSeances;

internal sealed class GenererSeancesHandler(IEmploiDuTempsRepository emplois, PlanificationSeances planification) : ICommandHandler<GenererSeancesCommand, Result<int>>
{
    public async Task<Result<int>> Handle(GenererSeancesCommand request, CancellationToken cancellationToken)
    {
        var lundi = PlanificationSeances.LundiDe(request.Lundi);
        var creees = 0;
        foreach (var edt in await emplois.PubliesAsync(cancellationToken))
        {
            creees += await planification.PlanifierAsync(edt, lundi, lundi.AddDays(6), cancellationToken);
        }

        return creees;
    }
}
