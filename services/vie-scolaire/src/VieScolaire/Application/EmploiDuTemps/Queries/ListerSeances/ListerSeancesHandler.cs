using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ListerSeances;

internal sealed class ListerSeancesHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ListerSeancesQuery, Result<IReadOnlyList<SeanceDto>>>
{
    public async Task<Result<IReadOnlyList<SeanceDto>>> Handle(ListerSeancesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.SeancesAsync(request.Du, request.Au, request.ClasseId, cancellationToken));
}
