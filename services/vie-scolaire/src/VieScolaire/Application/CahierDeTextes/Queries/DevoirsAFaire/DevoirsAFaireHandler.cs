using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;

internal sealed class DevoirsAFaireHandler(ILecteurVieScolaire lecteur, IReferentielLocal referentiel, TimeProvider temps) : IQueryHandler<DevoirsAFaireQuery, Result<IReadOnlyList<DevoirDto>>>
{
    public async Task<Result<IReadOnlyList<DevoirDto>>> Handle(DevoirsAFaireQuery request, CancellationToken cancellationToken)
    {
        if (await referentiel.ClasseDeLEleveAsync(request.EleveId, cancellationToken) is not { } classe)
        {
            return VieScolaireErrors.EleveInconnu;
        }

        return Result.Success(await lecteur.DevoirsAsync(classe, DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime), cancellationToken));
    }
}
