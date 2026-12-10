using Communication.Application.Abstractions;
using Communication.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class NotificationRepository(CommunicationDbContext db) : INotificationRepository
{
    public void Add(Notification notification) => db.Set<Notification>().Add(notification);

    public Task<Notification?> GetAsync(NotificationId id, CancellationToken cancellationToken) =>
        db.Set<Notification>().SingleOrDefaultAsync(n => n.Id == id, cancellationToken);


    // Chargées puis retirées : les tentatives (table liée) partent avec leur notification.
    public async Task<int> SupprimerTraiteesAsync(DateTimeOffset creeesAvant, int nombre, CancellationToken cancellationToken)
    {
        var traitees = await db.Set<Notification>().Where(n => n.Statut != StatutNotification.EnAttente && n.CreeeLe < creeesAvant)
            .OrderBy(n => n.CreeeLe).Take(nombre).ToListAsync(cancellationToken);
        db.Set<Notification>().RemoveRange(traitees);
        return traitees.Count;
    }
}
