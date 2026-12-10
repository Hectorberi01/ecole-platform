using BuildingBlocks.Domain;

namespace Communication.Domain.Messagerie;

public sealed record MessageEnvoye(ConversationId ConversationId, MessageId MessageId, Guid Auteur, DateTimeOffset OccurredAt) : IDomainEvent;
