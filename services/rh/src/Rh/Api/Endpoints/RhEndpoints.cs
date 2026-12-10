using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Rh.Application;
using Rh.Application.Queries.Ping;

namespace Rh.Api.Endpoints;

public static class RhEndpoints
{
    /// <summary>Routes du service sous /api/rh/v1.</summary>
    public static IEndpointRouteBuilder MapRhEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(RhModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapPersonnelEndpoints();
        api.MapTempsEndpoints();
        api.MapPaieEndpoints();
        return endpoints;
    }
}
