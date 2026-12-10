using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.DiffererLiberation;

internal sealed class DiffererLiberationHandler(IDemandeTransfertRepository demandes, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<DiffererLiberationCommand, Result>
{
    public async Task<Result> Handle(DiffererLiberationCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null || demande.EcoleOrigine.Value != courant.RequireEcoleId())
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        var motif = MotifReport.Depuis(request.Motif);
        return motif.IsFailure ? Result.Failure(motif.Error) : demande.Differer(motif.Value, temps);
    }
}
