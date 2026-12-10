using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Communication.Application;
using Communication.Application.Queries.Ping;

namespace Communication.Api.Endpoints;

public static class CommunicationEndpoints
{
    /// <summary>Routes du service sous /api/communication/v1. Hub temps réel /hubs/notifications : lot suivant.</summary>
    public static IEndpointRouteBuilder MapCommunicationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(CommunicationModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapNotificationsEndpoints();
        api.MapMessagerieEndpoints();
        api.MapAnnoncesEndpoints();
        return endpoints;
    }
}
