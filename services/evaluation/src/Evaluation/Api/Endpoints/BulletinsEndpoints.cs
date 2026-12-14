using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Evaluation.Application.Bulletins.Commands.ApprecierBulletin;
using Evaluation.Application.Bulletins.Commands.GenererBulletinsClasse;
using Evaluation.Application.Bulletins.Commands.PublierBulletins;
using Evaluation.Application.Bulletins.Commands.ValiderBulletins;
using Evaluation.Application.Bulletins.Queries.AppreciationsClasse;
using Evaluation.Application.Bulletins.Queries.EtatBulletins;
using Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

namespace Evaluation.Api.Endpoints;

internal static class BulletinsEndpoints
{
    public static void MapBulletinsEndpoints(this RouteGroupBuilder api)
    {
        var bulletins = api.SousDomaine("Bulletins");

        bulletins.MapPut("/eleves/{eleveId:guid}/bulletins/{periodeId:guid}/appreciations", (Guid eleveId, Guid periodeId, AppreciationsRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new ApprecierBulletinCommand(eleveId, periodeId, body.Matieres, body.Generale), ct).SansContenu())
            .Pour<ApprecierBulletinCommand>();

        bulletins.MapGet("/classes/{classeId:guid}/periodes/{periodeId:guid}/appreciations", (Guid classeId, Guid periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new AppreciationsClasseQuery(classeId, periodeId), ct).Ok())
            .Pour<AppreciationsClasseQuery>();

        bulletins.MapGet("/bulletins/etat", (Guid periodeId, ISender sender, CancellationToken ct) => sender.Send(new EtatBulletinsQuery(periodeId), ct).Ok())
            .Pour<EtatBulletinsQuery>();
        var classe = bulletins.MapGroup("/classes/{classeId:guid}/periodes/{periodeId:guid}/bulletins");

        classe.MapPost(string.Empty, (Guid classeId, Guid periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new GenererBulletinsClasseCommand(classeId, periodeId), ct).Ok())
            .Pour<GenererBulletinsClasseCommand>();

        classe.MapPost("/validation", (Guid classeId, Guid periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new ValiderBulletinsCommand(classeId, periodeId), ct).Ok())
            .Pour<ValiderBulletinsCommand>();

        classe.MapPost("/publication", (Guid classeId, Guid periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new PublierBulletinsCommand(classeId, periodeId), ct).Ok())
            .Pour<PublierBulletinsCommand>();

        // JSON par défaut, PDF avec Accept: application/pdf.
        bulletins.MapGet("/eleves/{eleveId:guid}/bulletins/{periodeId:guid}", (Guid eleveId, Guid periodeId, HttpRequest requete, ISender sender, CancellationToken ct) =>
                requete.VeutPdf()
                    ? sender.Send(new TelechargerBulletinQuery(eleveId, periodeId), ct).Fichier()
                    : sender.Send(new ObtenirBulletinQuery(eleveId, periodeId), ct).Ok())
            .Pour<ObtenirBulletinQuery>();
    }
}
