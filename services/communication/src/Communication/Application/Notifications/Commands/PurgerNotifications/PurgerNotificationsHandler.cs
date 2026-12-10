using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Notifications.Commands.PurgerNotifications;

internal sealed class PurgerNotificationsHandler(INotificationRepository notifications) : ICommandHandler<PurgerNotificationsCommand, Result<int>>
{
    /// <summary>Par passage : le reste part au passage suivant.</summary>
    public const int Lot = 5000;

    public async Task<Result<int>> Handle(PurgerNotificationsCommand request, CancellationToken cancellationToken) =>
        await notifications.SupprimerTraiteesAsync(request.CreeesAvant, Lot, cancellationToken);
}
