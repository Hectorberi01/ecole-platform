using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Paie.Queries.PeriodesPaie;

internal sealed class PeriodesPaieHandler(ILecteurRh lecteur) : IQueryHandler<PeriodesPaieQuery, Result<IReadOnlyList<PeriodePaieDto>>>
{
    public async Task<Result<IReadOnlyList<PeriodePaieDto>>> Handle(PeriodesPaieQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.PeriodesPaieAsync(cancellationToken));
}
