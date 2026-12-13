using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Application.Tarification.Commands.PublierGrilleTarifaire;
using Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;
using Finance.Application.Tarification.Queries.ListerGrilles;

namespace Finance.Api.Endpoints;

internal static class TarificationEndpoints
{
    public static void MapTarificationEndpoints(this RouteGroupBuilder api)
    {
        var grilles = api.SousDomaine("Tarification").MapGroup("/grilles-tarifaires/{anneeId:guid}/{niveau}");

        api.SousDomaine("Tarification").MapGet("/grilles-tarifaires", (Guid? anneeId, ISender sender, CancellationToken ct) => sender.Send(new ListerGrillesQuery(anneeId), ct).Ok())
            .Pour<ListerGrillesQuery>();

        grilles.MapPut(string.Empty, (Guid anneeId, string niveau, GrilleRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new SaisirGrilleTarifaireCommand(anneeId, niveau, body.Frais, body.Reductions ?? []), ct).Ok())
            .Pour<SaisirGrilleTarifaireCommand>();

        grilles.MapPost("/publication", (Guid anneeId, string niveau, ISender sender, CancellationToken ct) =>
                sender.Send(new PublierGrilleTarifaireCommand(anneeId, niveau), ct).Ok())
            .Pour<PublierGrilleTarifaireCommand>();
    }
}
