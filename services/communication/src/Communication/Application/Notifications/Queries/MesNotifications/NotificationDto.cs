namespace Communication.Application.Notifications.Queries.MesNotifications;

public sealed record NotificationDto(Guid Id, string Evenement, string Contenu, string Statut, string? Canal, DateTimeOffset CreeeLe);
