using BuildingBlocks.Messaging.Inbox;

namespace EcoleService.Infrastructure.Messaging;

/// <summary>Événements publiés (Publishes) et consommés (Subscribe) par le service.</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry) => ArgumentNullException.ThrowIfNull(registry);
}
