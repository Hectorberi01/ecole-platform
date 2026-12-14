using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Application.Recouvrement.Commands.EnvoyerSmsRelance;
using Finance.Application.Recouvrement.Commands.NoterAppel;
using Finance.Application.Recouvrement.Commands.NoterCourrier;
using Finance.Application.Recouvrement.Queries.HistoriqueRelances;
using Finance.Application.Recouvrement.Queries.ListerRelances;

namespace Finance.Api.Endpoints;

internal static class RecouvrementEndpoints
{
    public static void MapRecouvrementEndpoints(this RouteGroupBuilder api)
    {
        var relances = api.SousDomaine("Relances");

        relances.MapGet("/relances", (ISender sender, CancellationToken ct) => sender.Send(new ListerRelancesQuery(), ct).Ok())
            .Pour<ListerRelancesQuery>();

        relances.MapGet("/eleves/{eleveId:guid}/relances", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new HistoriqueRelancesQuery(eleveId), ct).Ok())
            .Pour<HistoriqueRelancesQuery>();

        relances.MapPost("/relances/{id:guid}/appels", (Guid id, AppelRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new NoterAppelCommand(id, body.Resultat, body.Note, body.Promesse), ct).SansContenu())
            .Pour<NoterAppelCommand>();

        relances.MapPost("/relances/{id:guid}/courrier", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new NoterCourrierCommand(id), ct).SansContenu())
            .Pour<NoterCourrierCommand>();

        relances.MapPost("/relances/{id:guid}/sms", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new EnvoyerSmsRelanceCommand(id), ct).SansContenu())
            .Pour<EnvoyerSmsRelanceCommand>();
    }
}
