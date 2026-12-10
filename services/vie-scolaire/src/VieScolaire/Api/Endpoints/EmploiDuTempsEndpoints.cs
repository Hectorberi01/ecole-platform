using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;
using VieScolaire.Application.EmploiDuTemps.Commands.PublierEmploiDuTemps;
using VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;

namespace VieScolaire.Api.Endpoints;

internal static class EmploiDuTempsEndpoints
{
    public static void MapEmploiDuTempsEndpoints(this RouteGroupBuilder api)
    {
        var edt = api.SousDomaine("Emploi du temps");

        // If-Match accepté : la version est l'ETag renvoyé par GET /emploi-du-temps.
        edt.MapPut("/classes/{classeId:guid}/emploi-du-temps", (Guid classeId, EmploiDuTempsRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DefinirEmploiDuTempsCommand(classeId, body.AnneeScolaireId, body.Creneaux), ct).Ok())
            .Pour<DefinirEmploiDuTempsCommand>();

        edt.MapPost("/classes/{classeId:guid}/emploi-du-temps/publication", (Guid classeId, AnneeRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new PublierEmploiDuTempsCommand(classeId, body.AnneeScolaireId), ct).SansContenu())
            .Pour<PublierEmploiDuTempsCommand>();

        edt.MapGet("/emploi-du-temps", (Guid classeId, ISender sender, CancellationToken ct) => sender.Send(new ObtenirEmploiDuTempsQuery(classeId), ct).Ok())
            .Pour<ObtenirEmploiDuTempsQuery>();
    }
}
