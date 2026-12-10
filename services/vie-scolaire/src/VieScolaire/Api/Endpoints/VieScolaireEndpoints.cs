using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using VieScolaire.Application;
using VieScolaire.Application.Queries.Ping;

namespace VieScolaire.Api.Endpoints;

public static class VieScolaireEndpoints
{
    /// <summary>Routes du service sous /api/vie-scolaire/v1.</summary>
    public static IEndpointRouteBuilder MapVieScolaireEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(VieScolaireModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapEmploiDuTempsEndpoints();
        api.MapPresencesEndpoints();
        api.MapDisciplineEndpoints();
        api.MapCahierDeTextesEndpoints();
        return endpoints;
    }
}
