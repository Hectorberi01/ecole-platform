using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Communication.Contracts.V1;
using Plateforme.Application.CreditsSms.Commands.DebiterSms;
using Plateforme.Application.FacturationSaas.Commands.CompterEleveFacture;
using Plateforme.Application.FacturationSaas.Commands.RapprocherEffectif;
using Plateforme.Application.FacturationSaas.Commands.RetirerEleveFacture;
using Scolarite.Contracts.V1;

namespace Plateforme.Application.IntegrationEvents;

/// <summary>Événements entrants traduits en commandes internes (l'inbox garantit un seul traitement).</summary>
internal sealed class EvenementsEntrants(ISender sender) :
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<EffectifConstate>,
    IIntegrationEventHandler<NotificationEnvoyee>
{
    public const string CanalSms = "Sms";

    public async Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        var commande = new CompterEleveFactureCommand(context.TenantId, data.AnneeScolaireId, data.EleveId);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(EleveInscrit));
    }

    /// <summary>Un élève réinscrit est facturé pour la nouvelle année.</summary>
    public async Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        var commande = new CompterEleveFactureCommand(context.TenantId, data.AnneeScolaireId, data.EleveId);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(EleveReinscrit));
    }

    public async Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new RetirerEleveFactureCommand(data.EcoleOrigineId, data.EleveOrigineId), cancellationToken)).LeverSiEchec(nameof(EleveTransfere));
    }

    public async Task HandleAsync(EffectifConstate data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        var commande = new RapprocherEffectifCommand(context.TenantId, data.AnneeScolaireId, data.Facturables, data.Transferes);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(EffectifConstate));
    }

    public async Task HandleAsync(NotificationEnvoyee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        // Seule la part prise sur les crédits achetés est débitée (le quota inclus est suivi par Communication).
        // Anciens messages sans imputation : tous les segments, comme avant.
        var achetes = data.SegmentsAchetes ?? data.SegmentsSms;
        if (data.Canal != CanalSms || achetes <= 0)
        {
            return;
        }

        var commande = new DebiterSmsCommand(context.TenantId, data.NotificationId, achetes);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(NotificationEnvoyee));
    }
}
