using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;

internal sealed class ObtenirFicheEleveHandler(ILecteurScolarite lecteur, IEleveRepository eleves, AccesParent acces)
    : IQueryHandler<ObtenirFicheEleveQuery, Result<FicheEleveDto>>
{
    public async Task<Result<FicheEleveDto>> Handle(ObtenirFicheEleveQuery request, CancellationToken cancellationToken)
    {
        if (acces.AgitEnParent)
        {
            var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
            if (eleve is null || !await acces.EstTuteurDeAsync(eleve, cancellationToken))
            {
                return ScolariteErrors.EleveIntrouvable;
            }
        }

        var fiche = await lecteur.FicheEleveAsync(request.EleveId, cancellationToken);
        return fiche is null ? ScolariteErrors.EleveIntrouvable : fiche;
    }
}
