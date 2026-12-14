using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Domain.Messagerie;

namespace Communication.Application.Messagerie.Commands.EnvoyerMessage;

internal sealed class EnvoyerMessageHandler(IConversationRepository conversations, IPersonnelEcole personnel, IAnnuaireContacts annuaire, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EnvoyerMessageCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(EnvoyerMessageCommand request, CancellationToken cancellationToken)
    {
        var auteur = courant.RequireId();
        if (request.ConversationId is null)
        {
            if (request.Destinataires is { Count: > 0 } destinataires && !await DansLEcoleAsync(destinataires, cancellationToken))
            {
                return CommunicationErrors.DestinataireHorsEcole;
            }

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

    /// <summary>Un parent écrit au personnel ; le personnel écrit au personnel et aux parents des élèves de l'école.</summary>
    private async Task<bool> DansLEcoleAsync(IReadOnlyList<Guid> destinataires, CancellationToken cancellationToken)
    {
        var membres = await personnel.MembresAsync(cancellationToken);
        var horsPersonnel = destinataires.Where(d => !membres.Contains(d)).ToList();
        if (horsPersonnel.Count == 0)
        {
            return true;
        }

        if (!courant.AUnDe(Roles.Personnel))
        {
            return false;
        }

        var parents = await annuaire.ParentsAvecCompteAsync(horsPersonnel, cancellationToken);
        return horsPersonnel.All(parents.Contains);
    }
}
