using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Notifications.Queries.MesNotifications;

internal sealed class MesNotificationsHandler(ILecteurCommunication lecteur, IUtilisateurCourant courant)
    : IQueryHandler<MesNotificationsQuery, Result<Page<NotificationDto>>>
{
    public async Task<Result<Page<NotificationDto>>> Handle(MesNotificationsQuery request, CancellationToken cancellationToken) =>
        await lecteur.NotificationsAsync(courant.RequireId(), request.Depuis, request.Pagination, cancellationToken);
}
