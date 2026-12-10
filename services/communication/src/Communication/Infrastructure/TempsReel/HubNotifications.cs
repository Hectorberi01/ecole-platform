using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Communication.Infrastructure.TempsReel;

/// <summary>
/// Hub /api/communication/v1/hubs/notifications : chaque utilisateur connecté reçoit ses signaux (nouveau message...). Le client recharge
/// ensuite par l'API ; aucun contenu ne passe par le hub. Jeton en query string access_token (WebSocket).
/// </summary>
[Authorize]
public sealed class HubNotifications : Hub
{
    public const string Chemin = "/api/communication/v1/hubs/notifications";
}
