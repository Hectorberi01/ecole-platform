using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ListerCreneaux;

internal sealed class ListerCreneauxHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ListerCreneauxQuery, Result<IReadOnlyList<CreneauClasseDto>>>
{
    public async Task<Result<IReadOnlyList<CreneauClasseDto>>> Handle(ListerCreneauxQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.CreneauxAsync(cancellationToken));
}
