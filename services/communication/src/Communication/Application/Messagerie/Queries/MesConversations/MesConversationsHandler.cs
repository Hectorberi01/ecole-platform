using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Messagerie.Queries.MesConversations;

internal sealed class MesConversationsHandler(ILecteurCommunication lecteur, IUtilisateurCourant courant)
    : IQueryHandler<MesConversationsQuery, Result<Page<ConversationDto>>>
{
    public async Task<Result<Page<ConversationDto>>> Handle(MesConversationsQuery request, CancellationToken cancellationToken) =>
        await lecteur.ConversationsAsync(courant.RequireId(), request.Pagination, cancellationToken);
}
