using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Notifications.Queries.MesNotifications;

/// <summary>Notifications reçues par l'utilisateur connecté dans l'école, les plus récentes d'abord. Depuis : lecture différentielle.</summary>
[Autoriser]
public sealed record MesNotificationsQuery(Pagination Pagination, DateTimeOffset? Depuis = null) : IQuery<Result<Page<NotificationDto>>>;
