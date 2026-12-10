namespace BuildingBlocks.Application.Securite;

/// <summary>La requête concerne une école mais aucune n'est sélectionnée : 400.</summary>
public sealed class EcoleRequiseException : Exception
{
    public EcoleRequiseException()
        : base("Aucune école n'est sélectionnée pour cette requête.")
    {
    }

    public EcoleRequiseException(string message)
        : base(message)
    {
    }

    public EcoleRequiseException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
