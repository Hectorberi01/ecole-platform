using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;

namespace Scolarite.Application.Inscriptions.Queries.ListerInscriptions;

internal sealed class ListerInscriptionsHandler(ILecteurScolarite lecteur) : IQueryHandler<ListerInscriptionsQuery, Result<IReadOnlyList<InscriptionDto>>>
{
    public async Task<Result<IReadOnlyList<InscriptionDto>>> Handle(ListerInscriptionsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.InscriptionsAsync(request.AnneeScolaireId, cancellationToken));
}
