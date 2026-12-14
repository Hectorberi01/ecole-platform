using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.RefuserTransfert;

internal sealed class RefuserTransfertHandler(IDemandeTransfertRepository demandes, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<RefuserTransfertCommand, Result>
{
    public async Task<Result> Handle(RefuserTransfertCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null || demande.EcoleAccueil.Value != courant.RequireEcoleId())
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        return demande.Refuser(request.Motif, temps);
    }
}
