namespace Communication.Contracts.V1;

/// <summary>Topics Kafka de Communication (clé du message = identifiant de l'agrégat).</summary>
public static class CommunicationTopics
{
    public const string Notification = "communication.notification.v1";
    public const string ModeleMessage = "communication.modele-message.v1";
    public const string Preferences = "communication.preferences.v1";
    public const string Conversation = "communication.conversation.v1";
    public const string Annonce = "communication.annonce.v1";
    public const string RendezVous = "communication.rendez-vous.v1";
    public const string QuotaSms = "communication.quota-sms.v1";
}
