using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Communication.Application.Messagerie.Commands.EnvoyerMessage;
using Communication.Application.Messagerie.Queries.MesConversations;

namespace Communication.Api.Endpoints;

internal static class MessagerieEndpoints
{
    public static void MapMessagerieEndpoints(this RouteGroupBuilder api)
    {
        var conversations = api.SousDomaine("Messagerie").MapGroup("/conversations");

        conversations.MapGet(string.Empty, ([AsParameters] PageDemandee page, ISender sender, CancellationToken ct) =>
                sender.Send(new MesConversationsQuery(page.Pagination), ct).Pagine())
            .Pour<MesConversationsQuery>();

        // Ouvrir une conversation = envoyer le premier message avec un sujet et des destinataires.
        conversations.MapPost(string.Empty, (OuvertureRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EnvoyerMessageCommand(body.Texte, null, body.Sujet, body.Destinataires), ct)
                    .Cree(id => $"/api/communication/v1/conversations/{id}"))
            .Pour<EnvoyerMessageCommand>();

        conversations.MapPost("/{id:guid}/messages", (Guid id, MessageRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EnvoyerMessageCommand(body.Texte, id), ct).SansContenu())
            .Pour<EnvoyerMessageCommand>("EnvoyerMessageDansConversation");
    }
}
