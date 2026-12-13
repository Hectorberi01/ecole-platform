using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Affectations.Queries.ListeAffectations;

internal sealed class ListeAffectationsHandler(ILecteurRh lecteur) : IQueryHandler<ListeAffectationsQuery, Result<IReadOnlyList<AffectationDto>>>
{
    public async Task<Result<IReadOnlyList<AffectationDto>>> Handle(ListeAffectationsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.AffectationsAsync(request.AnneeScolaireId, cancellationToken));
}
