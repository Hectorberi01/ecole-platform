using BuildingBlocks.Messaging.Inbox;
using Reporting.Application.IntegrationEvents;

namespace Reporting.Infrastructure.Messaging;

/// <summary>Événements consommés par le service (projections) ; Reporting ne publie rien.</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        var subscribe = typeof(SubscriptionRegistry).GetMethod(nameof(SubscriptionRegistry.Subscribe))!;
        foreach (var (descripteur, donnees) in ReportingAbonnements.Tous)
        {
            subscribe.MakeGenericMethod(donnees).Invoke(registry, [descripteur]);
        }
    }
}
