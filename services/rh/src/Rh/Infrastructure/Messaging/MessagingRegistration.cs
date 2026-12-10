using BuildingBlocks.Messaging.Inbox;
using Rh.Application.IntegrationEvents;

namespace Rh.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(RhEvenements.Tous).SubscribeAll(typeof(RhAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
