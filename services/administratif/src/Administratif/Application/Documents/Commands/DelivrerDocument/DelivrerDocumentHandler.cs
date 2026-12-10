using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.DelivrerDocument;

internal sealed class DelivrerDocumentHandler(IDemandeDocumentRepository demandes, Delivrance delivrance) : ICommandHandler<DelivrerDocumentCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DelivrerDocumentCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeDocumentId(request.DemandeId), cancellationToken);
        if (demande is null)
        {
            return AdministratifErrors.DemandeIntrouvable;
        }

        var document = await delivrance.DelivrerAsync(new EcoleId(demande.TenantId), demande.Eleve, demande.Type, cancellationToken);
        var service = document.IsSuccess ? demande.Servir(document.Value) : Result.Failure(document.Error);
        return service.IsSuccess ? document.Value.Numero.Valeur : service.Error;
    }
}
