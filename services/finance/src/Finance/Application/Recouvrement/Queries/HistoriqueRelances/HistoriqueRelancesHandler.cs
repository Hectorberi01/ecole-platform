using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Recouvrement.Queries.HistoriqueRelances;

internal sealed class HistoriqueRelancesHandler(ILecteurFinance lecteur) : IQueryHandler<HistoriqueRelancesQuery, Result<IReadOnlyList<ActionRelanceDto>>>
{
    public async Task<Result<IReadOnlyList<ActionRelanceDto>>> Handle(HistoriqueRelancesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.HistoriqueRelancesAsync(request.EleveId, cancellationToken));
}
