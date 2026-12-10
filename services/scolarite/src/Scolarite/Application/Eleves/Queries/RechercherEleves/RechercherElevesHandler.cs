using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;

namespace Scolarite.Application.Eleves.Queries.RechercherEleves;

internal sealed class RechercherElevesHandler(ILecteurScolarite lecteur) : IQueryHandler<RechercherElevesQuery, Result<Page<EleveResumeDto>>>
{
    public async Task<Result<Page<EleveResumeDto>>> Handle(RechercherElevesQuery request, CancellationToken cancellationToken) =>
        await lecteur.RechercherElevesAsync(request.Recherche?.Trim(), request.ClasseId, request.AnneeScolaireId, request.Pagination, cancellationToken);
}
