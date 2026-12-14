using Administratif.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.DocumentsEleve;

internal sealed class DocumentsEleveHandler(IDemandeDocumentRepository demandes, IDocumentRepository documents) : IQueryHandler<DocumentsEleveQuery, Result<DocumentsEleveDto>>
{
    public async Task<Result<DocumentsEleveDto>> Handle(DocumentsEleveQuery request, CancellationToken cancellationToken)
    {
        var liste = await demandes.DeLEleveAsync(request.EleveId, cancellationToken);
        var delivres = await documents.DeLEleveAsync(request.EleveId, cancellationToken);
        return new DocumentsEleveDto(
            liste.Select(d => new DemandeDocumentDto(d.Id.Value, d.Type.ToString(), d.DemandeeLe, d.Statut.ToString(), d.MotifRefus, d.Document?.Value)).ToList(),
            delivres.Select(d => new DocumentDelivreDto(d.Id.Value, d.Numero.Valeur, d.Type.ToString(), d.DelivreLe, d.Statut.ToString(), d.MotifAnnulation)).ToList());
    }
}
