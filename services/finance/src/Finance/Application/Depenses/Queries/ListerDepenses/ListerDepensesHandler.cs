using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Depenses.Queries.ListerDepenses;

internal sealed class ListerDepensesHandler(ILecteurFinance lecteur) : IQueryHandler<ListerDepensesQuery, Result<IReadOnlyList<DepenseDto>>>
{
    public async Task<Result<IReadOnlyList<DepenseDto>>> Handle(ListerDepensesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.DepensesAsync(cancellationToken));
}
