using BuildingBlocks.Messaging.Inbox;
using Finance.Application.IntegrationEvents;

namespace Finance.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(FinanceEvenements.Tous).SubscribeAll(typeof(FinanceSubscriptions), typeof(AssemblyMarker).Assembly);
    }
}
