using BuildingBlocks.Application.Events;
using Communication.Domain.Messagerie;
using Communication.Application.Abstractions;
using Microsoft.AspNetCore.SignalR;

namespace Communication.Infrastructure.TempsReel;

/// <summary>Nouveau message : signal aux autres participants de la conversation (sans SignalR enregistré, rien n'est envoyé).</summary>
internal sealed class SignalNouveauMessage(IConversationRepository conversations, IServiceProvider services) : IDomainEventHandler<MessageEnvoye>
{
    public async Task Handle(MessageEnvoye domainEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        if (services.GetService<IHubContext<HubNotifications>>() is not { } hub)
        {
            return;
        }

        var conversation = await conversations.GetAsync(domainEvent.ConversationId, cancellationToken);
        var destinataires = conversation?.Participants.Select(p => p.Id).Where(p => p != domainEvent.Auteur).Select(p => p.ToString()).ToList() ?? [];
        if (destinataires.Count > 0)
        {
            await hub.Clients.Users(destinataires).SendAsync("message", new { ConversationId = domainEvent.ConversationId.Value, MessageId = domainEvent.MessageId.Value }, cancellationToken);
        }
    }
}
