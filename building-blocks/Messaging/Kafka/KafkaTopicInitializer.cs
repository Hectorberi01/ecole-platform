using System.Globalization;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using BuildingBlocks.Messaging.Inbox;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.Kafka;

/// <summary>
/// Crée au démarrage les topics publiés, abonnés, leurs .retry et leurs .dlq, puis aligne leur rétention
/// (retention.ms) sur MessagingOptions ou sur la rétention propre du topic, y compris pour les topics déjà créés.
/// </summary>
internal sealed partial class KafkaTopicInitializer(SubscriptionRegistry registry, IOptions<MessagingOptions> options, ILogger<KafkaTopicInitializer> logger) : IHostedService
{
    public const string Retention = "retention.ms";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        TimeSpan Propre(string topic, TimeSpan parDefaut) => registry.Retentions.GetValueOrDefault(topic, parDefaut);
        var topics = registry.Published.Select(p => p.Topic)
            .Concat(registry.SubscribedTopics)
            .SelectMany(t => new[] { (Nom: t, Retention: Propre(t, settings.RetentionEvenements)), (Nom: KafkaTopics.DeadLetter(t), Retention: Propre(t, settings.RetentionEvenements)) })
            .Concat(registry.SubscribedTopics.Select(t => (Nom: KafkaTopics.Retry(t), Retention: Propre(t, settings.RetentionNouvellesTentatives))))
            .DistinctBy(t => t.Nom, StringComparer.Ordinal)
            .ToList();

        if (!settings.CreateTopics || !settings.EnableRelay && !settings.EnableConsumer || topics.Count == 0)
        {
            return;
        }

        using var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = settings.BootstrapServers }).Build();
        try
        {
            await admin.CreateTopicsAsync(topics.Select(t => new TopicSpecification
            {
                Name = t.Nom,
                NumPartitions = settings.TopicPartitions,
                ReplicationFactor = 1,
                Configs = new Dictionary<string, string>(StringComparer.Ordinal) { [Retention] = Millisecondes(t.Retention) },
            }));
        }
        catch (CreateTopicsException ex) when (ex.Results.All(r => r.Error.Code is ErrorCode.NoError or ErrorCode.TopicAlreadyExists))
        {
            // Topics déjà présents : leur rétention est alignée ci-dessous.
        }

        try
        {
            await admin.IncrementalAlterConfigsAsync(topics.ToDictionary(
                t => new ConfigResource { Type = ResourceType.Topic, Name = t.Nom },
                t => new List<ConfigEntry> { new() { Name = Retention, Value = Millisecondes(t.Retention), IncrementalOperation = AlterConfigOpType.Set } }));
        }
        catch (KafkaException ex)
        {
            // Sans droit de modification (cluster géré), le service démarre quand même : la rétention reste celle du cluster.
            LogRetentionNonAppliquee(logger, ex.Message);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static string Millisecondes(TimeSpan duree) => ((long)duree.TotalMilliseconds).ToString(CultureInfo.InvariantCulture);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Rétention des topics non appliquée : {Raison}")]
    private static partial void LogRetentionNonAppliquee(ILogger logger, string raison);
}
