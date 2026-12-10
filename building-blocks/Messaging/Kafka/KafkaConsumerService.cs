using System.Diagnostics;
using System.Globalization;
using System.Text;
using Confluent.Kafka;
using BuildingBlocks.Messaging.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.Kafka;

/// <summary>Consomme les topics abonnés et leurs .retry : nouvelles tentatives à délai croissant via {topic}.retry, puis {topic}.dlq. Commit après traitement.</summary>
internal sealed partial class KafkaConsumerService<TDbContext>(
    InboxProcessor<TDbContext> inbox,
    SubscriptionRegistry registry,
    IProducer<string, string> producer,
    IPauseConsommation pause,
    IOptions<MessagingOptions> options,
    TimeProvider timeProvider,
    ILogger<KafkaConsumerService<TDbContext>> logger) : BackgroundService
    where TDbContext : DbContext
{
    private static readonly TimeSpan Attente = TimeSpan.FromSeconds(1);

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        !options.Value.EnableConsumer ? Task.CompletedTask : Task.Factory.StartNew(() => ConsumeLoopAsync(stoppingToken), stoppingToken, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();

    private async Task ConsumeLoopAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var config = new ConsumerConfig
        {
            BootstrapServers = settings.BootstrapServers,
            GroupId = settings.ServiceName,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(registry.SubscribedTopics.Concat(registry.SubscribedTopics.Select(KafkaTopics.Retry)));
        try
        {
            var enPause = false;
            while (!stoppingToken.IsCancellationRequested)
            {
                // Partitions suspendues : Consume continue d'entretenir l'appartenance au groupe sans rien livrer.
                if (await pause.EstEnPauseAsync(stoppingToken))
                {
                    consumer.Pause(consumer.Assignment);
                    enPause = true;
                }
                else if (enPause)
                {
                    consumer.Resume(consumer.Assignment);
                    enPause = false;
                }

                ConsumeResult<string, string>? result;
                try
                {
                    result = consumer.Consume(Attente);
                }
                catch (ConsumeException ex)
                {
                    LogConsumeError(logger, ex.Error.Reason);
                    continue;
                }

                if (result is null)
                {
                    continue;
                }

                await HandleWithRetriesAsync(result, stoppingToken);
                consumer.Commit(result);
            }
        }
        catch (OperationCanceledException)
        {
            // Arrêt normal du service.
        }
        finally
        {
            consumer.Close();
        }
    }

    /// <summary>
    /// Traite un message du topic ou de son .retry. En échec : renvoi sur {topic}.retry avec un délai doublé à chaque tentative,
    /// puis {topic}.dlq après MaxRetries. Le message d'origine est validé (commit) dans tous les cas.
    /// </summary>
    internal async Task HandleWithRetriesAsync(ConsumeResult<string, string> result, CancellationToken cancellationToken)
    {
        var headers = result.Message.Headers;
        var topic = KafkaTopics.EstRetry(result.Topic) ? ReadHeader(headers, MessageHeaders.OriginalTopic) ?? result.Topic[..^KafkaTopics.SuffixeNouvelleTentative.Length] : result.Topic;
        var tentative = int.TryParse(ReadHeader(headers, MessageHeaders.Tentative), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0;
        await AttendreLeDelaiAsync(headers, cancellationToken);

        var traceParent = ReadHeader(headers, MessageHeaders.TraceParent);
        using var activity = MessagingDiagnostics.StartActivity($"{topic} process", ActivityKind.Consumer, traceParent, topic);
        activity?.SetTag("messaging.retry.attempt", tentative);
        try
        {
            var envelope = EnvelopeSerializer.Deserialize(result.Message.Value);
            activity?.SetTag("messaging.message.id", envelope.EventId.ToString());
            var outcome = await inbox.ProcessAsync(topic, envelope, cancellationToken);
            activity?.SetTag("ecole.inbox.outcome", outcome.ToString());
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            if (tentative >= options.Value.MaxRetries)
            {
                LogSentToDeadLetter(logger, topic, tentative, ex);
                await SendToDeadLetterAsync(result, topic, ex, cancellationToken);
                return;
            }

            var apres = timeProvider.GetUtcNow() + (options.Value.RetryBaseDelay * Math.Pow(2, tentative));
            LogRetryScheduled(logger, topic, tentative + 1, ex);
            await producer.ProduceAsync(KafkaTopics.Retry(topic), Copier(result.Message, topic, tentative + 1, apres, ex), cancellationToken);
        }
    }

    /// <summary>Un message de .retry attend son heure (consommation séquentielle : volume de nouvelles tentatives faible).</summary>
    private async Task AttendreLeDelaiAsync(Headers? headers, CancellationToken cancellationToken)
    {
        if (long.TryParse(ReadHeader(headers, MessageHeaders.ReessayerApres), NumberStyles.None, CultureInfo.InvariantCulture, out var ms))
        {
            var attente = DateTimeOffset.FromUnixTimeMilliseconds(ms) - timeProvider.GetUtcNow();
            if (attente > TimeSpan.Zero)
            {
                await Task.Delay(attente, timeProvider, cancellationToken);
            }
        }
    }

    private static Message<string, string> Copier(Message<string, string> message, string topic, int tentative, DateTimeOffset apres, Exception erreur)
    {
        var headers = new Headers();
        foreach (var header in message.Headers ?? [])
        {
            if (header.Key is not (MessageHeaders.Tentative or MessageHeaders.ReessayerApres or MessageHeaders.Error or MessageHeaders.OriginalTopic))
            {
                headers.Add(header.Key, header.GetValueBytes());
            }
        }

        headers.Add(MessageHeaders.OriginalTopic, Encoding.UTF8.GetBytes(topic));
        headers.Add(MessageHeaders.Tentative, Encoding.UTF8.GetBytes(tentative.ToString(CultureInfo.InvariantCulture)));
        headers.Add(MessageHeaders.ReessayerApres, Encoding.UTF8.GetBytes(apres.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture)));
        headers.Add(MessageHeaders.Error, Encoding.UTF8.GetBytes(erreur.Message));
        return new Message<string, string> { Key = message.Key, Value = message.Value, Headers = headers };
    }

    private async Task SendToDeadLetterAsync(ConsumeResult<string, string> result, string topic, Exception error, CancellationToken cancellationToken)
    {
        var headers = new Headers();
        foreach (var header in result.Message.Headers ?? [])
        {
            if (header.Key is not (MessageHeaders.Error or MessageHeaders.OriginalTopic))
            {
                headers.Add(header.Key, header.GetValueBytes());
            }
        }

        headers.Add(MessageHeaders.Error, Encoding.UTF8.GetBytes(error.Message));
        headers.Add(MessageHeaders.OriginalTopic, Encoding.UTF8.GetBytes(topic));

        await producer.ProduceAsync(
            KafkaTopics.DeadLetter(topic),
            new Message<string, string> { Key = result.Message.Key, Value = result.Message.Value, Headers = headers },
            cancellationToken);
    }

    private static string? ReadHeader(Headers? headers, string key) =>
        headers is not null && headers.TryGetLastBytes(key, out var bytes) ? Encoding.UTF8.GetString(bytes) : null;

    [LoggerMessage(Level = LogLevel.Warning, Message = "Erreur de consommation Kafka : {Reason}")]
    private static partial void LogConsumeError(ILogger logger, string reason);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Message de {Topic} en échec : nouvelle tentative {Tentative} programmée")]
    private static partial void LogRetryScheduled(ILogger logger, string topic, int tentative, Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "Message de {Topic} envoyé en DLQ après {Retries} nouvelles tentatives")]
    private static partial void LogSentToDeadLetter(ILogger logger, string topic, int retries, Exception exception);
}
