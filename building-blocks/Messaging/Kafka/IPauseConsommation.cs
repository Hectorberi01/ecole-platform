namespace BuildingBlocks.Messaging.Kafka;

/// <summary>Suspend la consommation en direct (sans perdre la position), par exemple pendant une reconstruction de projections.</summary>
public interface IPauseConsommation
{
    ValueTask<bool> EstEnPauseAsync(CancellationToken cancellationToken);
}
