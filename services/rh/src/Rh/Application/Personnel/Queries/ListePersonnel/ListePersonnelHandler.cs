using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Personnel.Queries.ListePersonnel;

internal sealed class ListePersonnelHandler(ILecteurRh lecteur) : IQueryHandler<ListePersonnelQuery, Result<IReadOnlyList<EmployeDto>>>
{
    public async Task<Result<IReadOnlyList<EmployeDto>>> Handle(ListePersonnelQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.PersonnelAsync(request.ActifsSeulement, cancellationToken));
}
