using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Bulletins.Commands.PublierBulletins;
using Evaluation.Domain.Bulletins;

namespace Evaluation.Application.Bulletins.Commands.GenererPdfBulletin;

internal sealed class GenererPdfBulletinHandler(IBulletinRepository bulletins, IGenerateurPdf pdf, IStockageFichiers stockage)
    : ICommandHandler<GenererPdfBulletinCommand, Result>
{
    public async Task<Result> Handle(GenererPdfBulletinCommand request, CancellationToken cancellationToken)
    {
        var bulletin = await bulletins.GetAsync(new BulletinId(request.BulletinId), cancellationToken);
        if (bulletin?.Pdf is null)
        {
            return Result.Failure(EvaluationErrors.BulletinIntrouvable);
        }

        if (await stockage.OuvrirAsync(bulletin.Pdf, cancellationToken) is { } existant)
        {
            await existant.DisposeAsync();
            return Result.Success();
        }

        var modele = new
        {
            bulletin.Eleve,
            bulletin.Classe,
            bulletin.Periode,
            Lignes = bulletin.Lignes.Select(l => new { Matiere = l.Matiere.Valeur, Coefficient = l.Coefficient.Valeur, Moyenne = l.Moyenne?.Valeur, Rang = l.Rang?.ToString(), Appreciation = l.Appreciation?.Texte }).ToList(),
            MoyenneGenerale = bulletin.MoyenneGenerale?.Valeur,
            Rang = bulletin.Rang?.ToString(),
        };
        await using var contenu = new MemoryStream(await pdf.GenererAsync(PublierBulletinsCommand.Gabarit, modele, cancellationToken));
        await stockage.EnregistrerAsync(bulletin.Pdf, contenu, Fichier.Pdf, cancellationToken);
        return Result.Success();
    }
}
