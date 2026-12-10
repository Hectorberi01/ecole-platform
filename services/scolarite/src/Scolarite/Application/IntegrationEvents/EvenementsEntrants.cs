using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Evaluation.Contracts.V1;
using Finance.Contracts.V1;
using Identite.Contracts.V1;
using Scolarite.Application.Eleves.Commands.LierCompteTuteur;
using Scolarite.Application.Eleves.Commands.ProposerReinscription;
using Scolarite.Application.Inscriptions.Commands.ValiderInscription;
using Scolarite.Application.Mobilite.Commands.AccueillirEleveTransfere;
using Scolarite.Application.Mobilite.Commands.CloturerTransfert;
using Scolarite.Contracts.V1;

namespace Scolarite.Application.IntegrationEvents;

/// <summary>Événements entrants traduits en commandes internes (l'inbox garantit un seul traitement).</summary>
internal sealed class EvenementsEntrants(ISender sender) :
    IIntegrationEventHandler<FraisInscriptionPayes>,
    IIntegrationEventHandler<DecisionConseilPrise>,
    IIntegrationEventHandler<CompteTuteurLie>,
    IIntegrationEventHandler<EleveLibere>,
    IIntegrationEventHandler<DossierTransfere>
{
    public async Task HandleAsync(FraisInscriptionPayes data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new ValiderInscriptionCommand(data.InscriptionId), cancellationToken)).LeverSiEchec(nameof(FraisInscriptionPayes));
    }

    /// <summary>Passage ou Redoublement : réinscription proposée. Les autres décisions ne concernent pas la scolarité.</summary>
    public async Task HandleAsync(DecisionConseilPrise data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Type is not ("Passage" or "Redoublement"))
        {
            return;
        }

        var commande = new ProposerReinscriptionCommand(data.EleveId, Redouble: data.Type == "Redoublement");
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(DecisionConseilPrise));
    }

    public async Task HandleAsync(CompteTuteurLie data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new LierCompteTuteurCommand(data.TuteurId, data.UtilisateurId), cancellationToken)).LeverSiEchec(nameof(CompteTuteurLie));
    }

    public async Task HandleAsync(EleveLibere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new CloturerTransfertCommand(data.DemandeTransfertId), cancellationToken)).LeverSiEchec(nameof(EleveLibere));
    }

    /// <summary>Publié au nom de l'école d'accueil : l'élève y est créé et inscrit.</summary>
    public async Task HandleAsync(DossierTransfere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new AccueillirEleveTransfereCommand(data.DemandeTransfertId), cancellationToken)).LeverSiEchec(nameof(DossierTransfere));
    }
}
