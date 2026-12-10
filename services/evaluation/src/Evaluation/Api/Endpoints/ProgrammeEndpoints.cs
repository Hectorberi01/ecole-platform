using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;

namespace Evaluation.Api.Endpoints;

internal static class ProgrammeEndpoints
{
    public static void MapProgrammeEndpoints(this RouteGroupBuilder api)
    {
        var programme = api.SousDomaine("Programme");

        // Le plan vaut pour le niveau (et la série) de la classe dans l'année.
        programme.MapPut("/classes/{classeId:guid}/plan-evaluation", (Guid classeId, PlanRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DefinirPlanEvaluationCommand(classeId, body.Matieres, body.PoidsInterrogations, body.PoidsDevoirs, body.PoidsCompositions), ct).Ok())
            .Pour<DefinirPlanEvaluationCommand>();
    }
}
