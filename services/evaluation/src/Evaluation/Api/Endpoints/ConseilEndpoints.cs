using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Evaluation.Application.Conseil.Commands.CloturerConseilDeClasse;
using Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;
using Evaluation.Application.Conseil.Commands.RetirerDecisionConseil;
using Evaluation.Application.Conseil.Queries.ListerConseils;
using Evaluation.Application.Echanges;

namespace Evaluation.Api.Endpoints;

/// <summary>Le conseil de classe est désigné par sa classe et sa période (il est créé à la première saisie).</summary>
internal static class ConseilEndpoints
{
    public static void MapConseilEndpoints(this RouteGroupBuilder api)
    {
        api.SousDomaine("Conseil de classe").MapGet("/conseils-de-classe", (Guid periodeId, ISender sender, CancellationToken ct) => sender.Send(new ListerConseilsQuery(periodeId), ct).Ok())
            .Pour<ListerConseilsQuery>();

        var conseil = api.SousDomaine("Conseil de classe").MapGroup("/classes/{classeId:guid}/periodes/{periodeId:guid}/conseil-de-classe");

        conseil.MapPut("/decisions", (Guid classeId, Guid periodeId, DecisionsRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EnregistrerDecisionsConseilCommand(classeId, periodeId, body.Date, body.FinDAnnee, body.Decisions), ct).Ok())
            .Pour<EnregistrerDecisionsConseilCommand>();

        conseil.MapDelete("/decisions/{eleveId:guid}/{categorie}", (Guid classeId, Guid periodeId, Guid eleveId, CategorieDecisionDto categorie, ISender sender, CancellationToken ct) =>
                sender.Send(new RetirerDecisionConseilCommand(classeId, periodeId, eleveId, categorie), ct).SansContenu())
            .Pour<RetirerDecisionConseilCommand>();

        conseil.MapPost("/cloture", (Guid classeId, Guid periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new CloturerConseilDeClasseCommand(classeId, periodeId), ct).SansContenu())
            .Pour<CloturerConseilDeClasseCommand>();
    }
}
