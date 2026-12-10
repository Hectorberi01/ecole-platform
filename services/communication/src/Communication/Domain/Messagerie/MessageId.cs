namespace Communication.Domain.Messagerie;

public readonly record struct MessageId(Guid Value)
{
    public static MessageId Nouveau() => new(Guid.CreateVersion7());
}
