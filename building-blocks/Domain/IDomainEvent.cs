namespace BuildingBlocks.Domain;

/// <summary>Fait métier survenu dans un agrégat, traité dans la même transaction.</summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
