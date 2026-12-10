namespace Communication.Domain.Notifications;

public readonly record struct TentativeEnvoiId(Guid Value)
{
    public static TentativeEnvoiId Nouveau() => new(Guid.CreateVersion7());
}
