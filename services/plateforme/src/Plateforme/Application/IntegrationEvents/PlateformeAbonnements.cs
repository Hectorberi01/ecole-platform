using BuildingBlocks.Application.Abstractions;
using Communication.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Plateforme.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par Plateforme.</summary>
public static class PlateformeAbonnements
{
    public static readonly IntegrationEventDescriptor EleveInscrit =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, ScolariteTypesEvenements.Version);

    /// <summary>Réinscription validée : même effet qu'une inscription (classe de la nouvelle année).</summary>
    public static readonly IntegrationEventDescriptor EleveReinscrit =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveTransfere =
        new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EffectifConstate =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EffectifConstate, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor NotificationEnvoyee =
        new(CommunicationTopics.Notification, CommunicationTypesEvenements.NotificationEnvoyee, CommunicationTypesEvenements.Version);
}
