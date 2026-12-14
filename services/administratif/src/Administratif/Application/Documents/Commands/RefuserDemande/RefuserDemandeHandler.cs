using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.RefuserDemande;

internal sealed class RefuserDemandeHandler(IDemandeDocumentRepository demandes) : ICommandHandler<RefuserDemandeCommand, Result>
{
    public async Task<Result> Handle(RefuserDemandeCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeDocumentId(request.DemandeId), cancellationToken);
        return demande is null ? Result.Failure(AdministratifErrors.DemandeIntrouvable) : demande.Refuser(request.Motif);
    }
}
