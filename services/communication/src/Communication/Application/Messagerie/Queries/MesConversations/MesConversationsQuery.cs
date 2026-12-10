using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Messagerie.Queries.MesConversations;

/// <summary>Conversations de l'utilisateur, la plus récemment active d'abord, avec le nombre de messages non lus.</summary>
[Autoriser]
public sealed record MesConversationsQuery(Pagination Pagination) : IQuery<Result<Page<ConversationDto>>>;
