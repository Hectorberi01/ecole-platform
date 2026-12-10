using BuildingBlocks.Application.Lecture;
using Communication.Application.Messagerie.Queries.MesConversations;
using Communication.Application.Notifications.Queries.MesNotifications;

namespace Communication.Application.Abstractions;

/// <summary>Modèles de lecture de l'utilisateur dans l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurCommunication
{
    Task<Page<ConversationDto>> ConversationsAsync(Guid utilisateur, Pagination pagination, CancellationToken cancellationToken);

    /// <summary>Plus récentes d'abord ; depuis : créées strictement après cet instant.</summary>
    Task<Page<NotificationDto>> NotificationsAsync(Guid utilisateur, DateTimeOffset? depuis, Pagination pagination, CancellationToken cancellationToken);
}
