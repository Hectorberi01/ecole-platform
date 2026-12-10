using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Scolarite.Application;
using Scolarite.Application.Queries.Ping;

namespace Scolarite.Api.Endpoints;

public static class ScolariteEndpoints
{
    /// <summary>Routes du service sous /api/scolarite/v1.</summary>
    public static IEndpointRouteBuilder MapScolariteEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(ScolariteModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapReferentielEndpoints();
        api.MapElevesEndpoints();
        api.MapInscriptionsEndpoints();
        api.MapMobiliteEndpoints();
        return endpoints;
    }
}
