using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BuildingBlocks.Web.Api;

public static class ApiV1
{
    public const string Version = "v1";

    /// <summary>
    /// Groupe /api/{service}/v1 : jeton exigé (sauf endpoints publics), If-Match pris en compte, ETag renvoyé.
    /// Publie aussi le document OpenAPI sur /api/{service}/v1/openapi.json.
    /// </summary>
    public static RouteGroupBuilder MapApiV1(this IEndpointRouteBuilder endpoints, string service)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        ArgumentException.ThrowIfNullOrWhiteSpace(service);

        endpoints.MapOpenApi($"/api/{service}/{{documentName}}/openapi.json").AllowAnonymous();
        return endpoints.MapGroup($"/api/{service}/{Version}")
            .RequireAuthorization()
            .AddEndpointFilter<ConcurrenceFilter>();
    }

    /// <summary>Sous-domaine : MapGroup sans préfixe, regroupé sous une étiquette OpenAPI.</summary>
    public static RouteGroupBuilder SousDomaine(this RouteGroupBuilder api, string nom)
    {
        ArgumentNullException.ThrowIfNull(api);
        return api.MapGroup(string.Empty).WithTags(nom);
    }
}
