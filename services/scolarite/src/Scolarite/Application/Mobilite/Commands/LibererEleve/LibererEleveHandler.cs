using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.LibererEleve;

internal sealed class LibererEleveHandler(IDemandeTransfertRepository demandes, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<LibererEleveCommand, Result>
{
    public async Task<Result> Handle(LibererEleveCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        return demande is null || demande.EcoleOrigine.Value != courant.RequireEcoleId()
            ? Result.Failure(ScolariteErrors.TransfertIntrouvable)
            : demande.Liberer(temps);
    }
}
