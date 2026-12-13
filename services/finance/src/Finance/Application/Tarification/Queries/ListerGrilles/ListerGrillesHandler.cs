using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Tarification.Queries.ListerGrilles;

internal sealed class ListerGrillesHandler(ILecteurFinance lecteur) : IQueryHandler<ListerGrillesQuery, Result<IReadOnlyList<GrilleDto>>>
{
    public async Task<Result<IReadOnlyList<GrilleDto>>> Handle(ListerGrillesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.GrillesAsync(request.AnneeScolaireId, cancellationToken));
}
