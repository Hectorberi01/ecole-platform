using Confluent.Kafka;
using BuildingBlocks.Messaging.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.Kafka;

/// <summary>
/// Relit les topics abonnés depuis leur début jusqu'à leur fin au moment de l'appel, et fait traiter par l'inbox
/// les messages retenus par le filtre. Rien n'est validé (commit) : la position du groupe en direct ne bouge pas.
/// Un message en échec est compté et sauté (ni .retry ni .dlq).
/// </summary>
public sealed partial class RelecteurEvenements<TDbContext>(
    InboxProcessor<TDbContext> inbox,
    SubscriptionRegistry registry,
    IOptions<MessagingOptions> options,
    ILogger<RelecteurEvenements<TDbContext>> logger)
    where TDbContext : DbContext
{
    private static readonly TimeSpan DelaiKafka = TimeSpan.FromSeconds(10);

    /// <summary>Sans message pendant ce délai alors que des partitions restent à lire : relecture arrêtée.</summary>
    public TimeSpan SilenceMaximum { get; init; } = TimeSpan.FromSeconds(30);

    public async Task<BilanRelecture> RelireAsync(Func<EventEnvelope, bool> filtre, Func<int, CancellationToken, Task>? progression, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        var settings = options.Value;
        var topics = registry.SubscribedTopics.ToHashSet(StringComparer.Ordinal);

        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = settings.BootstrapServers,
            GroupId = settings.ServiceName + ".relecture",
            EnableAutoCommit = false,
            AutoOffsetReset = AutoOffsetReset.Earliest,
        }).Build();

        var fins = new Dictionary<TopicPartition, long>();
        using (var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = settings.BootstrapServers }).Build())
        {
            foreach (var topic in admin.GetMetadata(DelaiKafka).Topics.Where(t => topics.Contains(t.Topic)))
            {
                foreach (var partition in topic.Partitions.Select(p => new TopicPartition(topic.Topic, p.PartitionId)))
                {
                    var bornes = consumer.QueryWatermarkOffsets(partition, DelaiKafka);
                    if (bornes.High > bornes.Low)
                    {
                        fins[partition] = bornes.High;
                    }
                }
            }
        }

        consumer.Assign(fins.Keys.Select(p => new TopicPartitionOffset(p, Offset.Beginning)));
        var (lus, traites, echecs) = (0, 0, 0);
        var dernierMessage = DateTime.UtcNow;
        while (fins.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var resultat = consumer.Consume(TimeSpan.FromSeconds(1));
            if (resultat is null)
            {
                if (DateTime.UtcNow - dernierMessage > SilenceMaximum)
                {
                    LogRelectureInterrompue(logger, fins.Count);
                    break;
                }

                continue;
            }

            dernierMessage = DateTime.UtcNow;
            if (!fins.TryGetValue(resultat.TopicPartition, out var fin) || resultat.Offset.Value >= fin)
            {
                Terminer(consumer, fins, resultat.TopicPartition);
                continue;
            }

            lus++;
            try
            {
                var enveloppe = EnvelopeSerializer.Deserialize(resultat.Message.Value);
                if (filtre(enveloppe) && await inbox.ProcessAsync(resultat.Topic, enveloppe, cancellationToken) == InboxOutcome.Processed)
                {
                    traites++;
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                echecs++;
                LogMessageEnEchec(logger, resultat.Topic, resultat.Offset.Value, ex);
            }

            if (resultat.Offset.Value >= fin - 1)
            {
                Terminer(consumer, fins, resultat.TopicPartition);
            }

            if (progression is not null && lus % 500 == 0)
            {
                await progression(lus, cancellationToken);
            }
        }

        var complete = fins.Count == 0;
        consumer.Close();
        return new BilanRelecture(lus, traites, echecs, complete);
    }

    private static void Terminer(IConsumer<string, string> consumer, Dictionary<TopicPartition, long> fins, TopicPartition partition)
    {
        fins.Remove(partition);
        consumer.Pause([partition]);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Relecture : message {Topic}@{Offset} en échec, ignoré.")]
    private static partial void LogMessageEnEchec(ILogger logger, string topic, long offset, Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "Relecture interrompue : {Partitions} partition(s) non lue(s) jusqu'au bout.")]
    private static partial void LogRelectureInterrompue(ILogger logger, int partitions);
}
