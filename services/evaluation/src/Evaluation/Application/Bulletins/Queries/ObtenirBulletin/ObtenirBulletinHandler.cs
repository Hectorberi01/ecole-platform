using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

internal sealed class ObtenirBulletinHandler(IBulletinRepository bulletins, IUtilisateurCourant courant) : IQueryHandler<ObtenirBulletinQuery, Result<BulletinDto>>
{
    public async Task<Result<BulletinDto>> Handle(ObtenirBulletinQuery request, CancellationToken cancellationToken)
    {
        var bulletin = await BulletinsVisibles.TrouverAsync(bulletins, courant, request.EleveId, request.PeriodeId, cancellationToken);
        return bulletin is null
            ? EvaluationErrors.BulletinIntrouvable
            : new BulletinDto(
                bulletin.Id.Value,
                bulletin.Eleve,
                bulletin.Classe,
                bulletin.Periode,
                bulletin.Statut.ToString(),
                bulletin.MoyenneGenerale?.Valeur,
                bulletin.Rang?.Position,
                bulletin.Rang?.Effectif,
                bulletin.AppreciationGenerale?.Texte,
                bulletin.Pdf is not null);
    }
}
