using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.Abonnements.Queries.ListerOffres;

internal sealed class ListerOffresHandler(ILecteurPlateforme lecteur) : IQueryHandler<ListerOffresQuery, Result<IReadOnlyList<OffreDto>>>
{
    public async Task<Result<IReadOnlyList<OffreDto>>> Handle(ListerOffresQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.OffresAsync(cancellationToken));
}
