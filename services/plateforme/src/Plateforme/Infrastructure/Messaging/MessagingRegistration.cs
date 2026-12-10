using BuildingBlocks.Messaging.Inbox;
using Plateforme.Application.IntegrationEvents;

namespace Plateforme.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(PlateformeEvenements.Tous).SubscribeAll(typeof(PlateformeAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
