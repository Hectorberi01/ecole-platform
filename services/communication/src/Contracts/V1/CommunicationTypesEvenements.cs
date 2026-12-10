namespace Communication.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class CommunicationTypesEvenements
{
    public const int Version = 1;

    public const string NotificationEnvoyee = "communication.notification-envoyee";
    public const string NotificationEchouee = "communication.notification-echouee";
    public const string ModeleMessageModifie = "communication.modele-message-modifie";
    public const string PreferencesModifiees = "communication.preferences-modifiees";
    public const string MessageEnvoye = "communication.message-envoye";
    public const string AnnoncePubliee = "communication.annonce-publiee";
    public const string RendezVousConfirme = "communication.rendez-vous-confirme";
    public const string QuotaSmsEpuise = "communication.quota-sms-epuise";
}
