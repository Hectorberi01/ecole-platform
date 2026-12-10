namespace Plateforme.Domain.Support;

public readonly record struct TicketSupportId(Guid Value)
{
    public static TicketSupportId Nouveau() => new(Guid.CreateVersion7());
}
