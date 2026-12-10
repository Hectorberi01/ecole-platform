namespace Plateforme.Domain.Support;

public readonly record struct MessageTicketId(Guid Value)
{
    public static MessageTicketId Nouveau() => new(Guid.CreateVersion7());
}
