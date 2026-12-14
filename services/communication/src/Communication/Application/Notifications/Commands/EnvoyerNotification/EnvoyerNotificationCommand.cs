using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Echanges;

namespace Communication.Application.Notifications.Commands.EnvoyerNotification;

/// <summary>
/// Message rendu depuis le modèle de l'école (ou le modèle par défaut), mis en file puis envoyé après le commit sur le meilleur canal :
/// push, WhatsApp, SMS (si quota), e-mail ; un canal en échec passe au suivant. Utilisateur, ou Telephone seul (code SMS), ou Email seul (code de mot de passe).
/// </summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Systeme = true)]
public sealed record EnvoyerNotificationCommand(
    EvenementDeclencheurDto Evenement, IReadOnlyDictionary<string, string> Variables, Guid? Utilisateur = null, string? Telephone = null, string? Email = null)
    : ICommand<Result<Guid>>;
