using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.VerifierDocument;

internal sealed class VerifierDocumentHandler(IDocumentRepository documents) : IQueryHandler<VerifierDocumentQuery, Result<DocumentVerifieDto>>
{
    public async Task<Result<DocumentVerifieDto>> Handle(VerifierDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await documents.ParJetonAsync(request.Jeton.Trim(), cancellationToken);
        if (document is null)
        {
            return AdministratifErrors.DocumentIntrouvable;
        }

        return new DocumentVerifieDto(document.Numero.Valeur, document.Type.ToString(), document.DelivreLe, document.Statut == StatutDocument.Annule);
    }
}
