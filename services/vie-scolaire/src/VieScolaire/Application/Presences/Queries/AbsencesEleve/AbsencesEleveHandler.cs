using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Application.Presences.Queries.ListerAbsences;

namespace VieScolaire.Application.Presences.Queries.AbsencesEleve;

internal sealed class AbsencesEleveHandler(ILecteurVieScolaire lecteur) : IQueryHandler<AbsencesEleveQuery, Result<IReadOnlyList<AbsenceDto>>>
{
    public async Task<Result<IReadOnlyList<AbsenceDto>>> Handle(AbsencesEleveQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.AbsencesAsync(null, request.EleveId, cancellationToken));
}
