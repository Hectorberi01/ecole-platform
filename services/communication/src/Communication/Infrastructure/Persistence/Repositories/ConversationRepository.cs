using Communication.Application.Abstractions;
using Communication.Domain.Messagerie;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class ConversationRepository(CommunicationDbContext db) : IConversationRepository
{
    public void Add(Conversation conversation) => db.Set<Conversation>().Add(conversation);

    // Local d'abord : une conversation ouverte dans la requête en cours n'est pas encore en base.
    public async Task<Conversation?> GetAsync(ConversationId id, CancellationToken cancellationToken) =>
        db.Set<Conversation>().Local.FirstOrDefault(c => c.Id == id)
            ?? await db.Set<Conversation>().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
}
