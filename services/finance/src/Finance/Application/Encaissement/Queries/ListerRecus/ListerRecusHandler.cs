using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Encaissement.Queries.ListerRecus;

internal sealed class ListerRecusHandler(ILecteurFinance lecteur) : IQueryHandler<ListerRecusQuery, Result<IReadOnlyList<RecuDto>>>
{
    public async Task<Result<IReadOnlyList<RecuDto>>> Handle(ListerRecusQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.RecusAsync(request.Depuis, null, cancellationToken));
}
