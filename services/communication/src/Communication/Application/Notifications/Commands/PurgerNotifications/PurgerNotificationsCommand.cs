using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Notifications.Commands.PurgerNotifications;

/// <summary>Tâche quotidienne par école : supprime les notifications traitées (envoyées ou échouées) créées avant cet instant. Renvoie le nombre.</summary>
[Autoriser(Systeme = true)]
public sealed record PurgerNotificationsCommand(DateTimeOffset CreeesAvant) : ICommand<Result<int>>;
