using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Plateforme.Application;
using Plateforme.Application.Queries.Ping;

namespace Plateforme.Api.Endpoints;

public static class PlateformeEndpoints
{
    /// <summary>Routes du service sous /api/plateforme/v1. Seul service (avec le reporting consolidé) à porter des identifiants d'école dans ses routes.</summary>
    public static IEndpointRouteBuilder MapPlateformeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(PlateformeModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapEcolesClientesEndpoints();
        api.MapFacturationEndpoints();
        api.MapSupportEndpoints();
        return endpoints;
    }
}
