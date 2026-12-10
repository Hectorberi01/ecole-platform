using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.AnnulerDocument;

internal sealed class AnnulerDocumentHandler(IDocumentRepository documents, TimeProvider temps) : ICommandHandler<AnnulerDocumentCommand, Result>
{
    public async Task<Result> Handle(AnnulerDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await documents.GetAsync(new DocumentId(request.DocumentId), cancellationToken);
        return document is null ? Result.Failure(AdministratifErrors.DocumentIntrouvable) : document.Annuler(request.Motif, temps);
    }
}
