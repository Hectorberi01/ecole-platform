using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web.Api;

/// <summary>Ajoute des en-têtes à une réponse avant son écriture.</summary>
public sealed class ReponseAvecEnTetes(IResult reponse, Action<HttpResponse> enTetes) : IResult
{
    public Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        enTetes(httpContext.Response);
        return reponse.ExecuteAsync(httpContext);
    }
}
