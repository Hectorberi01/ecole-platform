using System.Diagnostics;
using System.Globalization;
using System.Text;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.Outbox;

/// <summary>Relaie l'outbox vers Kafka. Plusieurs instances possibles grâce à UPDLOCK, READPAST (lignes verrouillées sautées).</summary>
internal sealed partial class OutboxRelay<TDbContext>(
    IServiceScopeFactory scopeFactory,
    IServiceProvider serviceProvider,
    TimeProvider timeProvider,
    IOptions<MessagingOptions> options,
    ILogger<OutboxRelay<TDbContext>> logger) : BackgroundService
    where TDbContext : DbContext
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.EnableRelay)
        {
            return;
        }

        var producer = serviceProvider.GetRequiredService<IProducer<string, string>>();
        while (!stoppingToken.IsCancellationRequested)
        {
            var published = 0;
            try
            {
                published = await RelayBatchAsync(producer, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogRelayFailed(logger, ex);
            }

            if (published == 0)
            {
                await Task.Delay(options.Value.OutboxPollingInterval, timeProvider, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }
    }

    internal async Task<int> RelayBatchAsync(IProducer<string, string> producer, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var batch = await db.Set<OutboxMessage>()
            .FromSqlRaw("SELECT TOP ({0}) * FROM outbox WITH (UPDLOCK, READPAST, ROWLOCK) WHERE processed_at IS NULL ORDER BY occurred_at", options.Value.OutboxBatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in batch)
        {
            using var activity = MessagingDiagnostics.StartActivity($"{message.Topic} publish", ActivityKind.Producer, message.TraceParent, message.Topic);
            try
            {
                await producer.ProduceAsync(message.Topic, ToKafkaMessage(message, activity), cancellationToken);
                message.ProcessedAt = timeProvider.GetUtcNow().UtcDateTime;
            }
            catch (ProduceException<string, string> ex)
            {
                message.Attempts++;
                message.LastError = ex.Error.Reason;
                activity?.SetStatus(ActivityStatusCode.Error, ex.Error.Reason);
                LogPublishFailed(logger, message.Id, message.Topic, ex);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return batch.Count(m => m.ProcessedAt is not null);
    }

    private static Message<string, string> ToKafkaMessage(OutboxMessage message, Activity? activity)
    {
        var headers = new Headers
        {
            { MessageHeaders.TenantId, Encoding.UTF8.GetBytes(message.TenantId.ToString()) },
            { MessageHeaders.EventType, Encoding.UTF8.GetBytes(message.EventType) },
            { MessageHeaders.EventVersion, Encoding.UTF8.GetBytes(message.EventVersion.ToString(CultureInfo.InvariantCulture)) },
            { MessageHeaders.ContentType, Encoding.UTF8.GetBytes(MessageHeaders.JsonContentType) },
        };

        var traceParent = activity?.Id ?? message.TraceParent;
        if (traceParent is not null)
        {
            headers.Add(MessageHeaders.TraceParent, Encoding.UTF8.GetBytes(traceParent));
        }

        return new Message<string, string> { Key = message.MessageKey, Value = message.Payload, Headers = headers };
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Relais de l'outbox en échec")]
    private static partial void LogRelayFailed(ILogger logger, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Publication de {MessageId} sur {Topic} en échec")]
    private static partial void LogPublishFailed(ILogger logger, Guid messageId, string topic, Exception exception);
}
