using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Annonces.Queries.ListerAnnonces;

internal sealed class ListerAnnoncesHandler(ILecteurCommunication lecteur) : IQueryHandler<ListerAnnoncesQuery, Result<IReadOnlyList<AnnonceDto>>>
{
    public async Task<Result<IReadOnlyList<AnnonceDto>>> Handle(ListerAnnoncesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.AnnoncesAsync(cancellationToken));
}
