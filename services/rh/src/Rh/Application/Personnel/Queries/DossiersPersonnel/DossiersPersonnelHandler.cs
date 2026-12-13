using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Personnel.Queries.DossiersPersonnel;

internal sealed class DossiersPersonnelHandler(ILecteurRh lecteur) : IQueryHandler<DossiersPersonnelQuery, Result<IReadOnlyList<DossierEmployeDto>>>
{
    public async Task<Result<IReadOnlyList<DossierEmployeDto>>> Handle(DossiersPersonnelQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.DossiersAsync(cancellationToken));
}
