namespace BuildingBlocks.Web.Api;

/// <summary>Requête HTTP mal formée (en-tête manquant ou invalide) : 400 avec un code.</summary>
public sealed class RequeteInvalideException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
