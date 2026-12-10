using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Plateforme.Application.Support.Commands.AccorderAccesAssistance;
using Plateforme.Application.Support.Commands.OuvrirTicket;
using Plateforme.Application.Support.Commands.RevoquerAcces;

namespace Plateforme.Api.Endpoints;

internal static class SupportEndpoints
{
    public static void MapSupportEndpoints(this RouteGroupBuilder api)
    {
        var support = api.SousDomaine("Support");

        support.MapPost("/tickets", (OuvrirTicketCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/plateforme/v1/tickets/{id}"))
            .Pour<OuvrirTicketCommand>();

        support.MapPost("/acces-assistance", (AccorderAccesAssistanceCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/plateforme/v1/acces-assistance/{id}"))
            .Pour<AccorderAccesAssistanceCommand>();

        support.MapDelete("/acces-assistance/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new RevoquerAccesCommand(id), ct).SansContenu())
            .Pour<RevoquerAccesCommand>();
    }
}
