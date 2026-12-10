using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Tests.Application.Fakes;

public sealed class NotificationsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Notification, NotificationId>(u), INotificationRepository
{

    public Task<int> SupprimerTraiteesAsync(DateTimeOffset creeesAvant, int nombre, CancellationToken cancellationToken) =>
        Task.FromResult(RetirerOu(n => n.Statut != StatutNotification.EnAttente && n.CreeeLe < creeesAvant));
}
