using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;

namespace Administratif.Application.Documents.Queries.TelechargerDocument;

internal sealed class TelechargerDocumentHandler(IDocumentRepository documents, IStockageFichiers stockage, IUtilisateurCourant courant)
    : IQueryHandler<TelechargerDocumentQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(TelechargerDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await documents.GetAsync(new DocumentId(request.DocumentId), cancellationToken);
        var visible = document is not null && (courant.AUnDe(Roles.Personnel) || courant.ElevesAccessibles is not { } enfants || enfants.Contains(document.Eleve));
        if (!visible || await stockage.OuvrirAsync(document!.Pdf, cancellationToken) is not { } flux)
        {
            return AdministratifErrors.DocumentIntrouvable;
        }

        await using (flux)
        {
            using var copie = new MemoryStream();
            await flux.CopyToAsync(copie, cancellationToken);
            return new Fichier($"{document.Numero.Valeur}.pdf", Fichier.Pdf, copie.ToArray());
        }
    }
}
