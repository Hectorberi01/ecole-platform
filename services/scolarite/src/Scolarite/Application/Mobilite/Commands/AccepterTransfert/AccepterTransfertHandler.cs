using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Mobilite.Commands.AccepterTransfert;

internal sealed class AccepterTransfertHandler(
    IDemandeTransfertRepository demandes,
    IClasseRepository classes,
    IInscriptionRepository inscriptions,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<AccepterTransfertCommand, Result>
{
    public async Task<Result> Handle(AccepterTransfertCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null || demande.EcoleAccueil.Value != courant.RequireEcoleId())
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        var classe = await classes.GetAsync(new ClasseId(request.ClasseId), cancellationToken);
        if (classe is null || classe.TenantId != demande.EcoleAccueil.Value)
        {
            return Result.Failure(ScolariteErrors.ClasseIntrouvable);
        }

        var places = classe.PlacesDisponibles(await inscriptions.EffectifEnCoursAsync(classe.Id, cancellationToken));
        return demande.Accepter(classe.Id, places, temps);
    }
}
