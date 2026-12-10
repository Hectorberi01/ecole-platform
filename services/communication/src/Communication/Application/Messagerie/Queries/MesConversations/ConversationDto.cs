namespace Communication.Application.Messagerie.Queries.MesConversations;

public sealed record ConversationDto(Guid Id, string Sujet, string DernierMessage, DateTimeOffset DernierMessageLe, int NonLus);
