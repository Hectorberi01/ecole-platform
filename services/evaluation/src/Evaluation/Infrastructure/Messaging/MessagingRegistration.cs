using BuildingBlocks.Messaging.Inbox;
using Evaluation.Application.IntegrationEvents;

namespace Evaluation.Infrastructure.Messaging;

/// <summary>Événements publiés et consommés par le service (abonnements reliés aux handlers d'intégration).</summary>
internal static class MessagingRegistration
{
    public static void Configure(SubscriptionRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.PublishesAll(EvaluationEvenements.Tous).SubscribeAll(typeof(EvaluationAbonnements), typeof(AssemblyMarker).Assembly);
    }
}
