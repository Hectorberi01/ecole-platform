using BuildingBlocks.Application.Abstractions;
using Communication.Contracts.V1;

namespace Communication.Application.IntegrationEvents;

/// <summary>Événements publiés par Communication.</summary>
public static class CommunicationEvenements
{
    private const int V = CommunicationTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor NotificationEnvoyee = new(CommunicationTopics.Notification, CommunicationTypesEvenements.NotificationEnvoyee, V);
    public static readonly IntegrationEventDescriptor NotificationEchouee = new(CommunicationTopics.Notification, CommunicationTypesEvenements.NotificationEchouee, V);
    public static readonly IntegrationEventDescriptor ModeleMessageModifie = new(CommunicationTopics.ModeleMessage, CommunicationTypesEvenements.ModeleMessageModifie, V);
    public static readonly IntegrationEventDescriptor PreferencesModifiees = new(CommunicationTopics.Preferences, CommunicationTypesEvenements.PreferencesModifiees, V);
    public static readonly IntegrationEventDescriptor MessageEnvoye = new(CommunicationTopics.Conversation, CommunicationTypesEvenements.MessageEnvoye, V);
    public static readonly IntegrationEventDescriptor AnnoncePubliee = new(CommunicationTopics.Annonce, CommunicationTypesEvenements.AnnoncePubliee, V);
    public static readonly IntegrationEventDescriptor RendezVousConfirme = new(CommunicationTopics.RendezVous, CommunicationTypesEvenements.RendezVousConfirme, V);
    public static readonly IntegrationEventDescriptor QuotaSmsEpuise = new(CommunicationTopics.QuotaSms, CommunicationTypesEvenements.QuotaSmsEpuise, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
        [NotificationEnvoyee, NotificationEchouee, ModeleMessageModifie, PreferencesModifiees, MessageEnvoye, AnnoncePubliee, RendezVousConfirme, QuotaSmsEpuise];
}
