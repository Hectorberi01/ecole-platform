using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Rh.Application.Temps.Commands.DeciderConge;
using Rh.Application.Temps.Commands.DemanderConge;
using Rh.Application.Temps.Commands.SoumettreMaFeuille;
using Rh.Application.Temps.Commands.ValiderFeuilleDHeures;
using Rh.Application.Temps.Queries.FeuillesHeures;
using Rh.Application.Temps.Queries.ListeConges;
using Rh.Application.Temps.Queries.MesHeures;

namespace Rh.Api.Endpoints;

internal static class TempsEndpoints
{
    public static void MapTempsEndpoints(this RouteGroupBuilder api)
    {
        var temps = api.SousDomaine("Temps et congés");

        temps.MapGet("/conges", (ISender sender, CancellationToken ct) => sender.Send(new ListeCongesQuery(), ct).Ok())
            .Pour<ListeCongesQuery>();

        temps.MapGet("/feuilles-heures", (ISender sender, CancellationToken ct) => sender.Send(new FeuillesHeuresQuery(), ct).Ok())
            .Pour<FeuillesHeuresQuery>();

        temps.MapPost("/feuilles-heures/{id:guid}/validation", (Guid id, ValidationFeuilleRequete? body, ISender sender, CancellationToken ct) =>
                sender.Send(new ValiderFeuilleDHeuresCommand(id, body?.Valide ?? true, body?.MotifRejet), ct).SansContenu())
            .Pour<ValiderFeuilleDHeuresCommand>();

        temps.MapPost("/conges", (DemanderCongeCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/rh/v1/conges/{id}"))
            .Pour<DemanderCongeCommand>();

        temps.MapPost("/conges/{id:guid}/decision", (Guid id, DecisionCongeRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DeciderCongeCommand(id, body.Accorde), ct).SansContenu())
            .Pour<DeciderCongeCommand>();

        temps.MapGet("/moi/heures", (string mois, ISender sender, CancellationToken ct) =>
                {
                    var (annee, numero) = MoisDePaie.Lire(mois);
                    return sender.Send(new MesHeuresQuery(annee, numero), ct).Ok();
                })
            .Pour<MesHeuresQuery>();

        temps.MapPost("/moi/heures/{mois}/soumission", (string mois, ISender sender, CancellationToken ct) =>
                {
                    var (annee, numero) = MoisDePaie.Lire(mois);
                    return sender.Send(new SoumettreMaFeuilleCommand(annee, numero), ct).SansContenu();
                })
            .Pour<SoumettreMaFeuilleCommand>();
    }
}
