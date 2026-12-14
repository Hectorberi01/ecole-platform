using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Recouvrement.Queries.ListerRelances;

internal sealed class ListerRelancesHandler(ILecteurFinance lecteur) : IQueryHandler<ListerRelancesQuery, Result<IReadOnlyList<RelanceDto>>>
{
    public async Task<Result<IReadOnlyList<RelanceDto>>> Handle(ListerRelancesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.RelancesAsync(cancellationToken));
}
