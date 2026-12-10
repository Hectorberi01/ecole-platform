namespace BuildingBlocks.Persistence.Socle;

/// <summary>École qui a eu de l'activité dans ce service (outbox ou inbox) : base des tâches planifiées par école.</summary>
public sealed class EcoleActive
{
    public Guid EcoleId { get; private set; }

    public DateTimeOffset VueLe { get; private set; }
}
