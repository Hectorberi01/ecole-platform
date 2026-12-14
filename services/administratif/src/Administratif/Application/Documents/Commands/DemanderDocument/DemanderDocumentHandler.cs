using Administratif.Application.Abstractions;
using Administratif.Application.Echanges;
using Administratif.Domain.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;

namespace Administratif.Application.Documents.Commands.DemanderDocument;

internal sealed class DemanderDocumentHandler(IDemandeDocumentRepository demandes, IUtilisateurCourant courant, TimeProvider temps) : ICommandHandler<DemanderDocumentCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(DemanderDocumentCommand request, CancellationToken cancellationToken)
    {
        var demande = DemandeDocument.Demander(new EcoleId(courant.RequireEcoleId()), request.EleveId, request.Type.VersDomaine(), courant.RequireId(), temps, parLaFamille: !courant.AUnDe(Roles.Personnel));
        demandes.Add(demande);
        return Task.FromResult(Result.Success(demande.Id.Value));
    }
}
