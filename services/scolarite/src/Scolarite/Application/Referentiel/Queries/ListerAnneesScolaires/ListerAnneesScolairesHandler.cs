using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;

namespace Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;

internal sealed class ListerAnneesScolairesHandler(ILecteurScolarite lecteur) : IQueryHandler<ListerAnneesScolairesQuery, Result<IReadOnlyList<AnneeScolaireDto>>>
{
    public async Task<Result<IReadOnlyList<AnneeScolaireDto>>> Handle(ListerAnneesScolairesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.AnneesScolairesAsync(cancellationToken));
}
