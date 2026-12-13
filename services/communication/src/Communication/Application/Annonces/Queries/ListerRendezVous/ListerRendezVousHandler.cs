using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Annonces.Queries.ListerRendezVous;

internal sealed class ListerRendezVousHandler(ILecteurCommunication lecteur) : IQueryHandler<ListerRendezVousQuery, Result<IReadOnlyList<RendezVousDto>>>
{
    public async Task<Result<IReadOnlyList<RendezVousDto>>> Handle(ListerRendezVousQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.RendezVousAsync(cancellationToken));
}
