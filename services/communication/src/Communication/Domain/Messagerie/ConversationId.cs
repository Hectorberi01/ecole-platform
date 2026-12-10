namespace Communication.Domain.Messagerie;

public readonly record struct ConversationId(Guid Value)
{
    public static ConversationId Nouveau() => new(Guid.CreateVersion7());
}
