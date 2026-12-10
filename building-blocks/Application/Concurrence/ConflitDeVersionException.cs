namespace BuildingBlocks.Application.Concurrence;

/// <summary>La ressource a changé depuis sa lecture : 409.</summary>
public sealed class ConflitDeVersionException : Exception
{
    public ConflitDeVersionException(string message)
        : base(message)
    {
    }

    public ConflitDeVersionException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
