using Communication.Domain.Messagerie;

namespace Communication.Application.Abstractions;

public interface IConversationRepository
{
    void Add(Conversation conversation);

    Task<Conversation?> GetAsync(ConversationId id, CancellationToken cancellationToken);
}
