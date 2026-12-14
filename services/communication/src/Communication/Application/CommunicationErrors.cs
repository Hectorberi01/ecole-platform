using BuildingBlocks.Domain.Results;

namespace Communication.Application;

public static class CommunicationErrors
{
    public static readonly Error ContactInconnu = Error.NotFound("notification.contact-inconnu", "Destinataire inconnu dans l'école.");
    public static readonly Error DestinataireHorsEcole = Error.Forbidden("conversation.destinataire-hors-ecole", "Destinataire inconnu dans l'école : personnel de l'école, ou parent d'un élève pour le personnel.");
    public static readonly Error ConversationIntrouvable = Error.NotFound("conversation.introuvable", "Conversation introuvable.");
    public static readonly Error RendezVousIntrouvable = Error.NotFound("rendez-vous.introuvable", "Rendez-vous introuvable.");
}
