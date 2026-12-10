using BuildingBlocks.Web.Auth;
using Microsoft.AspNetCore.SignalR;

namespace Communication.Infrastructure.TempsReel;

/// <summary>Utilisateur SignalR = claim sub du jeton.</summary>
internal sealed class UtilisateurParSujet : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) => connection?.User?.FindFirst(EcoleClaims.Subject)?.Value;
}
