using Administratif.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.RegistreDocuments;

internal sealed class RegistreDocumentsHandler(IDemandeDocumentRepository demandes, IDocumentRepository documents) : IQueryHandler<RegistreDocumentsQuery, Result<RegistreDocumentsDto>>
{
    public async Task<Result<RegistreDocumentsDto>> Handle(RegistreDocumentsQuery request, CancellationToken cancellationToken)
    {
        var liste = await demandes.DeLEcoleAsync(cancellationToken);
        var delivres = await documents.DeLEcoleAsync(cancellationToken);
        return new RegistreDocumentsDto(
            liste.Select(d => new DemandeRegistreDto(d.Id.Value, d.Eleve, d.Type.ToString(), d.DemandeeLe, d.Statut.ToString(), d.MotifRefus, d.Document?.Value, d.ParLaFamille)).ToList(),
            delivres.Select(d => new DocumentRegistreDto(d.Id.Value, d.Eleve, d.Numero.Valeur, d.Type.ToString(), d.DelivreLe, d.Statut.ToString(), d.MotifAnnulation)).ToList());
    }
}
