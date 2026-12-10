namespace Identite.Contracts.V1;

/// <summary>Topics Kafka d'Identite (clé du message = identifiant de l'agrégat).</summary>
public static class IdentiteTopics
{
    public const string Ecole = "identite.ecole.v1";
    public const string Utilisateur = "identite.utilisateur.v1";
    public const string Session = "identite.session.v1";

    /// <summary>Codes OTP à envoyer par SMS : rétention courte (RetentionOtp), lu par Communication seulement.</summary>
    public const string Otp = "identite.otp.v1";

    /// <summary>Le code expire en 5 minutes : rien à garder au-delà. Déclarée par Identite et Communication.</summary>
    public static readonly TimeSpan RetentionOtp = TimeSpan.FromHours(1);
}
