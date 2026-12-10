using System.Reflection;
using BuildingBlocks.Application.Securite;
using Microsoft.AspNetCore.Builder;

namespace BuildingBlocks.Web.Api;

public static class Acces
{
    /// <summary>
    /// Reprend l'accès déclaré sur la requête : [Public] = sans jeton et débit limité ; [Autoriser(roles)] = policy par rôle.
    /// La couche Application revérifie les rôles et la portée (sa classe, ses enfants).
    /// </summary>
    /// <param name="endpoint">Endpoint à protéger.</param>
    /// <param name="nom">Nom de l'endpoint (OpenAPI) quand la requête sert à plusieurs routes ; sinon le nom de la requête.</param>
    public static RouteHandlerBuilder Pour<TRequete>(this RouteHandlerBuilder endpoint, string? nom = null)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        var type = typeof(TRequete);
        endpoint.WithName(nom ?? type.Name);

        if (type.GetCustomAttribute<PublicAttribute>() is not null)
        {
            return endpoint.AllowAnonymous().RequireRateLimiting(PolitiquesApi.DebitPublic);
        }

        var autoriser = type.GetCustomAttribute<AutoriserAttribute>()
            ?? throw new InvalidOperationException($"{type.Name} ne déclare ni [Public] ni [Autoriser].");
        return autoriser.Roles.Count switch
        {
            0 => endpoint,
            1 => endpoint.RequireAuthorization(autoriser.Roles.Single()),
            _ => endpoint.RequireAuthorization(p => p.RequireRole(autoriser.Roles)),
        };
    }

    /// <summary>Endpoint sans jeton hors requête Application (webhook) : débit public.</summary>
    public static RouteHandlerBuilder Anonyme(this RouteHandlerBuilder endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return endpoint.AllowAnonymous().RequireRateLimiting(PolitiquesApi.DebitPublic);
    }
}
