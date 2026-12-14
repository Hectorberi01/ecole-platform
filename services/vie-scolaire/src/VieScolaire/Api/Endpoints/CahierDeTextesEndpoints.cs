using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using VieScolaire.Application.CahierDeTextes.Commands.RemplirCahierDeTextes;
using VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;
using VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;

namespace VieScolaire.Api.Endpoints;

internal static class CahierDeTextesEndpoints
{
    public static void MapCahierDeTextesEndpoints(this RouteGroupBuilder api)
    {
        var cahier = api.SousDomaine("Cahier de textes");

        cahier.MapGet("/cahier-de-textes", (DateOnly du, DateOnly au, ISender sender, CancellationToken ct) => sender.Send(new ListerCahierQuery(du, au), ct).Ok())
            .Pour<ListerCahierQuery>();

        cahier.MapPut("/seances/{id:guid}/cahier-de-textes", (Guid id, CahierRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new RemplirCahierDeTextesCommand(body.ClasseId, body.Matiere, body.Date, body.Contenu, id, body.Devoir), ct).Ok())
            .Pour<RemplirCahierDeTextesCommand>();

        cahier.MapGet("/devoirs", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new DevoirsAFaireQuery(eleveId), ct).Ok())
            .Pour<DevoirsAFaireQuery>();
    }
}
