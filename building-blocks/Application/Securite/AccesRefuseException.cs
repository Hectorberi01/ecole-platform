namespace BuildingBlocks.Application.Securite;

/// <summary>Accès refusé : 401 sans authentification, 403 sinon.</summary>
public sealed class AccesRefuseException : Exception
{
    public AccesRefuseException()
        : this("Accès refusé.")
    {
    }

    public AccesRefuseException(string message)
        : this(message, authentifie: true)
    {
    }

    public AccesRefuseException(string message, Exception innerException)
        : base(message, innerException) => Authentifie = true;

    public AccesRefuseException(string message, bool authentifie)
        : base(message) => Authentifie = authentifie;

    public bool Authentifie { get; }
}
