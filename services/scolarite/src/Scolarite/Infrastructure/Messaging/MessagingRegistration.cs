using BuildingBlocks.Messaging.Inbox;
using Scolarite.Application.IntegrationEvents;

namespace Scolarite.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(ScolariteEvenements.Tous).SubscribeAll(typeof(ScolariteAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
