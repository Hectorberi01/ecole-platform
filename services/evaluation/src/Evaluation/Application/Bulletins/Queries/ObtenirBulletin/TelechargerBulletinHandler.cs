using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

internal sealed class TelechargerBulletinHandler(IBulletinRepository bulletins, IStockageFichiers stockage, IUtilisateurCourant courant)
    : IQueryHandler<TelechargerBulletinQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(TelechargerBulletinQuery request, CancellationToken cancellationToken)
    {
        var bulletin = await BulletinsVisibles.TrouverAsync(bulletins, courant, request.EleveId, request.PeriodeId, cancellationToken);
        if (bulletin?.Pdf is null || await stockage.OuvrirAsync(bulletin.Pdf, cancellationToken) is not { } flux)
        {
            return EvaluationErrors.BulletinIntrouvable;
        }

        await using (flux)
        {
            using var copie = new MemoryStream();
            await flux.CopyToAsync(copie, cancellationToken);
            return new Fichier($"bulletin-{bulletin.Eleve}-{bulletin.Periode}.pdf", Fichier.Pdf, copie.ToArray());
        }
    }
}
