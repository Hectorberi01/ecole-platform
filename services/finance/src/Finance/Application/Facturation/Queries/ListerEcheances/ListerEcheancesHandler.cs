using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Facturation.Queries.ListerEcheances;

internal sealed class ListerEcheancesHandler(ILecteurFinance lecteur) : IQueryHandler<ListerEcheancesQuery, Result<IReadOnlyList<EcheanceEleveDto>>>
{
    public async Task<Result<IReadOnlyList<EcheanceEleveDto>>> Handle(ListerEcheancesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.EcheancesAsync(cancellationToken));
}
