namespace BuildingBlocks.Application.Abstractions;

/// <summary>Contexte d'exécution courant (requête HTTP ou message consommé), repris dans l'enveloppe Kafka.</summary>
public interface IRequestContext
{
    string CorrelationId { get; }

    string? CausationId { get; }

    string? ActorId { get; }
}
