using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Notifications.Envois;

/// <summary>
/// Travailleur d'envoi : remet une notification de la file. Volontairement PAS une commande : aucune transaction n'est
/// ouverte pendant les appels aux fournisseurs. Renvoie true quand la notification est traitée (envoyée ou échouée).
/// </summary>
[Autoriser(Systeme = true)]
public sealed record RemettreNotificationRequete(Guid NotificationId) : IRequest<Result<bool>>;
