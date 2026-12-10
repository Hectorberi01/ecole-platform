using Communication.Domain.Notifications;

namespace Communication.Application.Abstractions;

public interface INotificationRepository
{
    void Add(Notification notification);

    Task<Notification?> GetAsync(NotificationId id, CancellationToken cancellationToken);

    /// <summary>Supprime au plus nombre notifications envoyées ou échouées créées avant cet instant.</summary>
    Task<int> SupprimerTraiteesAsync(DateTimeOffset creeesAvant, int nombre, CancellationToken cancellationToken);
}
