using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Application.Caisse.Commands.CloturerCaisse;
using Finance.Application.Caisse.Commands.OuvrirCaisse;
using Finance.Application.Caisse.Queries.JournalDeCaisse;
using Finance.Application.Caisse.Queries.SessionCourante;

namespace Finance.Api.Endpoints;

internal static class CaisseEndpoints
{
    public static void MapCaisseEndpoints(this RouteGroupBuilder api)
    {
        var sessions = api.SousDomaine("Caisse").MapGroup("/caisses/sessions");

        sessions.MapGet("/courante", (ISender sender, CancellationToken ct) => sender.Send(new SessionCouranteQuery(), ct).Ok())
            .Pour<SessionCouranteQuery>();

        sessions.MapPost(string.Empty, (OuvrirCaisseCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/finance/v1/caisses/sessions/{id}"))
            .Pour<OuvrirCaisseCommand>();

        sessions.MapPost("/{id:guid}/cloture", (Guid id, ClotureRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new CloturerCaisseCommand(id, body.MontantCompte), ct).SansContenu())
            .Pour<CloturerCaisseCommand>();

        sessions.MapGet("/{id:guid}/journal", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new JournalDeCaisseQuery(id), ct).Ok())
            .Pour<JournalDeCaisseQuery>();
    }
}
