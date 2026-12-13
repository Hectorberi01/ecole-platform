using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.Presences.Queries.ListerAbsences;

internal sealed class ListerAbsencesHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ListerAbsencesQuery, Result<IReadOnlyList<AbsenceDto>>>
{
    public async Task<Result<IReadOnlyList<AbsenceDto>>> Handle(ListerAbsencesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.AbsencesAsync(request.Depuis, null, cancellationToken));
}
