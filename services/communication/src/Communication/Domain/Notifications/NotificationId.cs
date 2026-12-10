namespace Communication.Domain.Notifications;

public readonly record struct NotificationId(Guid Value)
{
    public static NotificationId Nouveau() => new(Guid.CreateVersion7());
}
