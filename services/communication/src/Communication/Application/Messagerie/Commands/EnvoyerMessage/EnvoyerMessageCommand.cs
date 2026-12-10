using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Messagerie.Commands.EnvoyerMessage;

/// <summary>Sans ConversationId : nouvelle conversation (Sujet et Destinataires obligatoires). Renvoie l'identifiant de la conversation.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent)]
public sealed record EnvoyerMessageCommand(string Texte, Guid? ConversationId = null, string? Sujet = null, IReadOnlyList<Guid>? Destinataires = null)
    : ICommand<Result<Guid>>;
