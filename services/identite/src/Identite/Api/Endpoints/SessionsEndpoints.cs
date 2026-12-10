using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Identite.Application.Autorisations.Queries.ObtenirMesContextes;
using Identite.Application.Sessions.Commands.RevoquerSession;

namespace Identite.Api.Endpoints;

internal static class SessionsEndpoints
{
    public static void MapSessionsEndpoints(this RouteGroupBuilder api)
    {
        var sessions = api.SousDomaine("Sessions");

        sessions.MapDelete("/sessions/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new RevoquerSessionCommand(id), ct).SansContenu())
            .Pour<RevoquerSessionCommand>();

        sessions.MapGet("/moi/contextes", (ISender sender, CancellationToken ct) => sender.Send(new ObtenirMesContextesQuery(), ct).Ok())
            .Pour<ObtenirMesContextesQuery>();
    }
}
