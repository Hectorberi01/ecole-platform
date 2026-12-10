using BuildingBlocks.Messaging.Inbox;
using VieScolaire.Application.IntegrationEvents;

namespace VieScolaire.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(VieScolaireEvenements.Tous).SubscribeAll(typeof(VieScolaireAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
