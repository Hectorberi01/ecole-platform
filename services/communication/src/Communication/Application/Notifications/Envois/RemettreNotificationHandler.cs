using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Application.Notifications.Envois;

internal sealed class RemettreNotificationHandler(INotificationRepository notifications, IPreferencesRepository preferences, RemiseNotification remise)
    : IRequestHandler<RemettreNotificationRequete, Result<bool>>
{
    public async Task<Result<bool>> Handle(RemettreNotificationRequete request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetAsync(new NotificationId(request.NotificationId), cancellationToken);
        if (notification is null || notification.Statut != StatutNotification.EnAttente)
        {
            // Déjà traitée (message rejoué) ou purgée : rien à envoyer.
            return true;
        }

        var prefs = await preferences.DeAsync(notification.Destinataire.Utilisateur, cancellationToken);
        await remise.RemettreAsync(notification, prefs, cancellationToken);
        return notification.Statut != StatutNotification.EnAttente;
    }
}
