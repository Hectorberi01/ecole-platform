using Administratif.Application.IntegrationEvents;
using BuildingBlocks.Messaging.Inbox;

namespace Administratif.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(AdministratifEvenements.Tous).SubscribeAll(typeof(AdministratifAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
