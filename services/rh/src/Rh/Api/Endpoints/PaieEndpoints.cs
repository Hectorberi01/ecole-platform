using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Rh.Application.Paie.Commands.AccorderAvance;
using Rh.Application.Paie.Commands.MarquerPaiePayee;
using Rh.Application.Paie.Commands.PreparerPaie;
using Rh.Application.Paie.Commands.ValiderPaie;
using Rh.Application.Paie.Queries.MonBulletinDePaie;
using Rh.Application.Paie.Queries.PeriodesPaie;

namespace Rh.Api.Endpoints;

/// <summary>Une période de paie est désignée par son mois : /periodes-paie/2026-10.</summary>
internal static class PaieEndpoints
{
    public static void MapPaieEndpoints(this RouteGroupBuilder api)
    {
        var paie = api.SousDomaine("Paie");

        paie.MapGet("/periodes-paie", (ISender sender, CancellationToken ct) => sender.Send(new PeriodesPaieQuery(), ct).Ok())
            .Pour<PeriodesPaieQuery>();

        paie.MapPost("/periodes-paie", (PreparerPaieCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(_ => $"/api/rh/v1/periodes-paie/{MoisDePaie.Ecrire(body.Annee, body.Mois)}"))
            .Pour<PreparerPaieCommand>();

        paie.MapPost("/periodes-paie/{id}/validation", (string id, ISender sender, CancellationToken ct) =>
                {
                    var (annee, mois) = MoisDePaie.Lire(id);
                    return sender.Send(new ValiderPaieCommand(annee, mois), ct).SansContenu();
                })
            .Pour<ValiderPaieCommand>();

        paie.MapPost("/periodes-paie/{id}/paiement", (string id, ISender sender, CancellationToken ct) =>
                {
                    var (annee, mois) = MoisDePaie.Lire(id);
                    return sender.Send(new MarquerPaiePayeeCommand(annee, mois), ct).SansContenu();
                })
            .Pour<MarquerPaiePayeeCommand>();

        paie.MapPost("/avances", (AccorderAvanceCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<AccorderAvanceCommand>();

        paie.MapGet("/moi/bulletins-paie/{mois}", (string mois, ISender sender, CancellationToken ct) =>
                {
                    var (annee, numero) = MoisDePaie.Lire(mois);
                    return sender.Send(new MonBulletinDePaieQuery(annee, numero), ct).Fichier();
                })
            .Pour<MonBulletinDePaieQuery>();
    }
}
