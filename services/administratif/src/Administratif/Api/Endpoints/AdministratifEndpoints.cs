using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Administratif.Application;
using Administratif.Application.Queries.Ping;

namespace Administratif.Api.Endpoints;

public static class AdministratifEndpoints
{
    /// <summary>Routes du service sous /api/administratif/v1.</summary>
    public static IEndpointRouteBuilder MapAdministratifEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(AdministratifModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapDocumentsEndpoints();
        api.MapExamensEndpoints();
        return endpoints;
    }
}
