using BuildingBlocks.Messaging.Inbox;
using Identite.Contracts.V1;
using Identite.Application.IntegrationEvents;

namespace Identite.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(IdentiteEvenements.Tous).AvecRetention(IdentiteTopics.Otp, IdentiteTopics.RetentionOtp)
            .SubscribeAll(typeof(IdentiteAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
