using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.AccueillirEleveTransfere;

internal sealed class AccueillirEleveTransfereHandler(
    IDemandeTransfertRepository demandes,
    IIdentiteEleveRepository identites,
    IInscriptionRepository inscriptions,
    IClasseRepository classes,
    IAnneeScolaireRepository annees,
    CreationEleve creation,
    TimeProvider temps) : ICommandHandler<AccueillirEleveTransfereCommand, Result>
{
    public async Task<Result> Handle(AccueillirEleveTransfereCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null)
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        if (demande.Statut == StatutTransfert.Accueilli)
        {
            return Result.Success();
        }

        var identite = await identites.GetAsync(demande.IdentiteEleve, cancellationToken);
        var classe = demande.ClasseAccueil is { } c ? await classes.GetAsync(c, cancellationToken) : null;
        var annee = classe is null ? null : await annees.GetAsync(classe.AnneeScolaireId, cancellationToken);
        if (identite is null || classe is null || annee is null || demande.EtatCivilTransmis is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        var accueilli = await creation.CreerEleveAsync(demande.EcoleAccueil, demande.EtatCivilTransmis, null, identite, cancellationToken);
        if (accueilli.IsFailure)
        {
            return Result.Failure(accueilli.Error);
        }

        var eleve = accueilli.Value.Eleve;
        var inscription = ServiceInscription.Demander(
            eleve, annee, classe, [], await inscriptions.EffectifEnCoursAsync(classe.Id, cancellationToken), arriveParTransfert: true, temps);
        if (inscription.IsFailure)
        {
            return Result.Failure(inscription.Error);
        }

        inscriptions.Add(inscription.Value);
        return demande.ConfirmerAccueil(eleve.Id, temps);
    }
}
