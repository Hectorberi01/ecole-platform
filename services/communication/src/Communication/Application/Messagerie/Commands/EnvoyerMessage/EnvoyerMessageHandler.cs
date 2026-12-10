using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Messagerie;

namespace Communication.Application.Messagerie.Commands.EnvoyerMessage;

internal sealed class EnvoyerMessageHandler(IConversationRepository conversations, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EnvoyerMessageCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(EnvoyerMessageCommand request, CancellationToken cancellationToken)
    {
        var auteur = courant.RequireId();
        if (request.ConversationId is null)
        {
            var ouverte = Conversation.Ouvrir(new EcoleId(courant.RequireEcoleId()), request.Sujet!, auteur, request.Destinataires!.ToList(), request.Texte, temps);
            if (ouverte.IsFailure)
            {
                return ouverte.Error;
            }

            conversations.Add(ouverte.Value);
            return ouverte.Value.Id.Value;
        }

        var conversation = await conversations.GetAsync(new ConversationId(request.ConversationId.Value), cancellationToken);
        if (conversation is null)
        {
            return CommunicationErrors.ConversationIntrouvable;
        }

        var envoi = conversation.Envoyer(auteur, request.Texte, temps);
        return envoi.IsSuccess ? conversation.Id.Value : envoi.Error;
    }
}
