namespace BuildingBlocks.Messaging.Kafka;

internal sealed class AucunePause : IPauseConsommation
{
    public ValueTask<bool> EstEnPauseAsync(CancellationToken cancellationToken) => ValueTask.FromResult(false);
}
