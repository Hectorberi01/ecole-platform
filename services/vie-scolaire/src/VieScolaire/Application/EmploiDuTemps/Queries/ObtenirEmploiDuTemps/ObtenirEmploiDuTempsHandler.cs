using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;

internal sealed class ObtenirEmploiDuTempsHandler(ILecteurVieScolaire lecteur) : IQueryHandler<ObtenirEmploiDuTempsQuery, Result<EmploiDuTempsDto>>
{
    public async Task<Result<EmploiDuTempsDto>> Handle(ObtenirEmploiDuTempsQuery request, CancellationToken cancellationToken) =>
        await lecteur.EmploiDuTempsAsync(request.ClasseId, cancellationToken) is { } edt ? edt : VieScolaireErrors.EmploiDuTempsIntrouvable;
}
