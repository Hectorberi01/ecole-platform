using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.AnnulerTransfert;

internal sealed class AnnulerTransfertHandler(
    IDemandeTransfertRepository demandes,
    IEleveRepository eleves,
    AccesParent acces,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<AnnulerTransfertCommand, Result>
{
    public async Task<Result> Handle(AnnulerTransfertCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null || demande.EcoleOrigine.Value != courant.RequireEcoleId())
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        var eleve = await eleves.GetAsync(demande.EleveOrigine, cancellationToken);
        if (eleve is null || !await acces.EstTuteurDeAsync(eleve, cancellationToken))
        {
            return Result.Failure(ScolariteErrors.PasTuteur);
        }

        return demande.Annuler(request.Motif, temps);
    }
}
