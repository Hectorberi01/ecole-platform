using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Bulletins.Commands.GenererPdfBulletin;
using Evaluation.Application.Bulletins.Commands.ImporterBulletinsRecus;
using Evaluation.Contracts.V1;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Evaluation.Application.IntegrationEvents;

/// <summary>Copies locales (données de référence, écrites avec l'inbox) et import des bulletins à l'accueil d'un élève transféré.</summary>
internal sealed class EvenementsEntrants(IAlimentationReferentiel referentiel, ISender sender) :
    IIntegrationEventHandler<EnseignantAffecte>,
    IIntegrationEventHandler<AffectationRetiree>,
    IIntegrationEventHandler<ClasseCreee>,
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<EleveAccueilliParTransfert>,
    IIntegrationEventHandler<BulletinPublie>
{
    public Task HandleAsync(EnseignantAffecte data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.AffecterAsync(data.AffectationId, data.UtilisateurId, data.ClasseId, data.Matiere, cancellationToken);

    public Task HandleAsync(AffectationRetiree data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.RetirerAffectationAsync(data.AffectationId, cancellationToken);

    public Task HandleAsync(ClasseCreee data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.EnregistrerClasseAsync(data.ClasseId, data.AnneeScolaireId, data.Niveau, data.Serie, cancellationToken);

    public Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.InscrireAsync(data.ClasseId, data.EleveId, cancellationToken);

    public Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.InscrireAsync(data.ClasseId, data.EleveId, cancellationToken);

    public Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.EnregistrerDepartAsync(data.DemandeTransfertId, data.EcoleOrigineId, data.EleveOrigineId, cancellationToken);

    public async Task HandleAsync(EleveAccueilliParTransfert data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var commande = new ImporterBulletinsRecusCommand(data.DemandeTransfertId, data.EcoleAccueilId, data.EleveAccueilId);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(EleveAccueilliParTransfert));
    }

    public async Task HandleAsync(BulletinPublie data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new GenererPdfBulletinCommand(data.BulletinId), cancellationToken)).LeverSiEchec(nameof(BulletinPublie));
    }
}
