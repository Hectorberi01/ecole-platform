using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Temps.Queries.ListeConges;

internal sealed class ListeCongesHandler(ILecteurRh lecteur) : IQueryHandler<ListeCongesQuery, Result<IReadOnlyList<CongeDto>>>
{
    public async Task<Result<IReadOnlyList<CongeDto>>> Handle(ListeCongesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.CongesAsync(cancellationToken));
}
