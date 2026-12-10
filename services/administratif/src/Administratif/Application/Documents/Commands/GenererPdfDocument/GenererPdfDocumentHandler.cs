using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.GenererPdfDocument;

internal sealed class GenererPdfDocumentHandler(IDocumentRepository documents, IGenerateurPdf pdf, IStockageFichiers stockage, ISignatureQr qr)
    : ICommandHandler<GenererPdfDocumentCommand, Result>
{
    public async Task<Result> Handle(GenererPdfDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await documents.GetAsync(new DocumentId(request.DocumentId), cancellationToken);
        if (document is null)
        {
            return Result.Failure(AdministratifErrors.DocumentIntrouvable);
        }

        if (await stockage.OuvrirAsync(document.Pdf, cancellationToken) is { } existant)
        {
            await existant.DisposeAsync();
            return Result.Success();
        }

        // Contenu figé à la délivrance : le PDF imprime exactement ce que l'empreinte scelle.
        var modele = new { Type = document.Type.ToString(), Numero = document.Numero.Valeur, document.Contenu.Champs, Qr = qr.LienVerification(document.Jeton.Valeur) };
        await using var flux = new MemoryStream(await pdf.GenererAsync(Delivrance.Gabarit, modele, cancellationToken));
        await stockage.EnregistrerAsync(document.Pdf, flux, Fichier.Pdf, cancellationToken);
        return Result.Success();
    }
}
