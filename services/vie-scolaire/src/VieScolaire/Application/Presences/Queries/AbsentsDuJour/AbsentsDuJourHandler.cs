using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.Presences.Queries.AbsentsDuJour;

internal sealed class AbsentsDuJourHandler(ILecteurVieScolaire lecteur, TimeProvider temps) : IQueryHandler<AbsentsDuJourQuery, Result<IReadOnlyList<AbsentDto>>>
{
    public async Task<Result<IReadOnlyList<AbsentDto>>> Handle(AbsentsDuJourQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.AbsentsAsync(request.Jour ?? DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime), cancellationToken));
}
