using BuildingBlocks.Application.Messaging;
using EcoleService.Application;
using EcoleService.Application.Queries.Ping;

namespace EcoleService.Api.Endpoints;

public static class EcoleServiceEndpoints
{
    /// <summary>Routes publiques du service, toutes sous /api/srv-slug.</summary>
    public static IEndpointRouteBuilder MapEcoleServiceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup($"/api/{EcoleServiceModule.Name}").RequireAuthorization();

        group.MapGet("/ping", async (ISender sender, CancellationToken ct) => Results.Ok(await sender.Send(new PingQuery(), ct)))
            .AllowAnonymous()
            .WithName("srv-slug-ping");

        return endpoints;
    }
}
