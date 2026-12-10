namespace BuildingBlocks.Application.Abstractions;

/// <summary>Événement d'intégration refusé par la commande interne : l'inbox le rejoue puis le met de côté, il n'est jamais perdu.</summary>
public sealed class EvenementRejeteException : Exception
{
    public EvenementRejeteException()
    {
    }

    public EvenementRejeteException(string message)
        : base(message)
    {
    }

    public EvenementRejeteException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
