using Confluent.Kafka;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Messaging.Inbox;
using BuildingBlocks.Messaging.Kafka;
using BuildingBlocks.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging;

public static class DependencyInjection
{
    /// <summary>Outbox, relais, consommateur avec inbox et DLQ pour le DbContext du service.</summary>
    public static IServiceCollection AddEcoleMessaging<TDbContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<SubscriptionRegistry>? configure = null)
        where TDbContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOptions<MessagingOptions>()
            .Bind(configuration.GetSection(MessagingOptions.SectionName))
            .PostConfigure(o => o.BootstrapServers ??= configuration.GetConnectionString("kafka"))
            .Validate(o => !string.IsNullOrWhiteSpace(o.ServiceName), "Messaging:ServiceName est obligatoire.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.BootstrapServers), "Kafka : ConnectionStrings:kafka ou Messaging:BootstrapServers est obligatoire.")
            .ValidateOnStart();

        var registry = new SubscriptionRegistry();
        configure?.Invoke(registry);
        services.AddSingleton(registry);
        services.TryAddSingleton(TimeProvider.System);

        services.TryAddSingleton(sp => new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = sp.GetRequiredService<IOptions<MessagingOptions>>().Value.BootstrapServers,
            EnableIdempotence = true,
            Acks = Acks.All,
        }).Build());

        services.AddScoped<IIntegrationEventPublisher, OutboxPublisher<TDbContext>>();
        services.AddSingleton<InboxProcessor<TDbContext>>();
        services.TryAddSingleton<IPauseConsommation, AucunePause>();
        services.AddSingleton<RelecteurEvenements<TDbContext>>();

        services.AddHostedService<KafkaTopicInitializer>();
        services.AddHostedService<OutboxRelay<TDbContext>>();
        if (registry.Subscriptions.Count > 0)
        {
            services.AddHostedService<KafkaConsumerService<TDbContext>>();
        }

        return services;
    }
}
