namespace BuildingBlocks.Application.Abstractions;

/// <summary>Alimenté par le middleware Web ou par le consommateur Kafka.</summary>
public sealed class RequestContext : IRequestContext
{
    public string CorrelationId { get; private set; } = Guid.CreateVersion7().ToString();

    public string? CausationId { get; private set; }

    public string? ActorId { get; private set; }

    public void Set(string correlationId, string? causationId, string? actorId)
    {
        CorrelationId = correlationId;
        CausationId = causationId;
        ActorId = actorId;
    }
}
