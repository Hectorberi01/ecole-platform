using BuildingBlocks.Application.Concurrence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Web.Api;

/// <summary>If-Match ("3" ou W/"3", valeur de la rowversion) sur une modification : version exigée pour la ressource {id}. Renvoie l'ETag obtenu.</summary>
internal sealed class ConcurrenceFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var version = http.RequestServices.GetRequiredService<VersionAttendue>();
        if (!HttpMethods.IsGet(http.Request.Method) && http.Request.Headers.IfMatch.ToString() is { Length: > 0 } ifMatch && ifMatch != "*")
        {
            if (!Etag.TryLire(ifMatch, out var attendue))
            {
                throw new RequeteInvalideException("concurrence.if-match-invalide", "En-tête If-Match invalide : attendu \"<version>\".");
            }

            var ressource = Guid.TryParse(http.GetRouteValue("id")?.ToString(), out var id) ? id : (Guid?)null;
            version.Exiger(ressource, attendue);
        }

        var resultat = await next(context);
        return version.Obtenue is { } obtenue && resultat is IResult reponse
            ? new ReponseAvecEnTetes(reponse, r => r.Headers.ETag = Etag.Ecrire(obtenue))
            : resultat;
    }
}
