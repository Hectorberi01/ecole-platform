using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Temps.Queries.FeuillesHeures;

internal sealed class FeuillesHeuresHandler(ILecteurRh lecteur) : IQueryHandler<FeuillesHeuresQuery, Result<IReadOnlyList<FeuilleHeuresDto>>>
{
    public async Task<Result<IReadOnlyList<FeuilleHeuresDto>>> Handle(FeuillesHeuresQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.FeuillesHeuresAsync(cancellationToken));
}
