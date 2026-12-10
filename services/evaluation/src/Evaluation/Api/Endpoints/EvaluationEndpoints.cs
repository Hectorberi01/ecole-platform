using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Evaluation.Application;
using Evaluation.Application.Queries.Ping;

namespace Evaluation.Api.Endpoints;

public static class EvaluationEndpoints
{
    /// <summary>Routes du service sous /api/evaluation/v1.</summary>
    public static IEndpointRouteBuilder MapEvaluationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(EvaluationModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapProgrammeEndpoints();
        api.MapNotesEndpoints();
        api.MapBulletinsEndpoints();
        api.MapConseilEndpoints();
        return endpoints;
    }
}
