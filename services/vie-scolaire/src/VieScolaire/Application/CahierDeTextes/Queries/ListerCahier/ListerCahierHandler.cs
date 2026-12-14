using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;

internal sealed class ListerCahierHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ListerCahierQuery, Result<IReadOnlyList<EntreeCahierDto>>>
{
    public async Task<Result<IReadOnlyList<EntreeCahierDto>>> Handle(ListerCahierQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.CahierAsync(request.Du, request.Au, cancellationToken));
}
