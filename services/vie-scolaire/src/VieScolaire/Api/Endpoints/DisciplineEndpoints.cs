using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using VieScolaire.Application.Discipline.Commands.ProposerSanction;
using VieScolaire.Application.Discipline.Commands.SignalerIncident;
using VieScolaire.Application.Discipline.Commands.ValiderSanction;
using VieScolaire.Application.Discipline.Queries.ListerIncidents;
using VieScolaire.Application.Discipline.Queries.ListerSanctions;

namespace VieScolaire.Api.Endpoints;

internal static class DisciplineEndpoints
{
    public static void MapDisciplineEndpoints(this RouteGroupBuilder api)
    {
        var discipline = api.SousDomaine("Discipline");

        discipline.MapGet("/incidents", (ISender sender, CancellationToken ct) => sender.Send(new ListerIncidentsQuery(), ct).Ok())
            .Pour<ListerIncidentsQuery>();

        discipline.MapGet("/sanctions", (ISender sender, CancellationToken ct) => sender.Send(new ListerSanctionsQuery(), ct).Ok())
            .Pour<ListerSanctionsQuery>();

        discipline.MapPost("/incidents", (SignalerIncidentCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/vie-scolaire/v1/incidents/{id}"))
            .Pour<SignalerIncidentCommand>();

        discipline.MapPost("/sanctions", (ProposerSanctionCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/vie-scolaire/v1/sanctions/{id}"))
            .Pour<ProposerSanctionCommand>();

        discipline.MapPost("/sanctions/{id:guid}/validation", (Guid id, ValidationRequete? body, ISender sender, CancellationToken ct) =>
                sender.Send(new ValiderSanctionCommand(id, body?.Validee ?? true, body?.MotifRefus), ct).SansContenu())
            .Pour<ValiderSanctionCommand>();
    }
}
