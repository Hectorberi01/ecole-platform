namespace BuildingBlocks.Application.Behaviors;

/// <summary>Requête invalide : erreurs par champ, traduites en 400 ValidationProblem.</summary>
public sealed class RequestValidationException : Exception
{
    public RequestValidationException()
        : this(new Dictionary<string, string[]>())
    {
    }

    public RequestValidationException(string message)
        : base(message) => Errors = new Dictionary<string, string[]>();

    public RequestValidationException(string message, Exception innerException)
        : base(message, innerException) => Errors = new Dictionary<string, string[]>();

    public RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("La requête est invalide.") => Errors = errors;

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
