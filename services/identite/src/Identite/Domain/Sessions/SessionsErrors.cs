using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Sessions;

public static class SessionsErrors
{
    public static readonly Error HacheInvalide = Error.Validation("session.hache-invalide", "L'empreinte doit être un SHA-256 en hexadécimal.");

    public static readonly Error AppareilInvalide = Error.Validation("session.appareil-invalide", "L'identifiant de l'appareil est invalide.");

    public static readonly Error TropDeDemandes =
        Error.Conflict("otp.trop-de-demandes", $"Au plus {DemandeOtp.DemandesMaximumParFenetre} codes par quart d'heure pour un même numéro.");

    public static readonly Error TropDeDemandesReinitialisation =
        Error.Conflict("reinitialisation.trop-de-demandes", $"Au plus {DemandeReinitialisation.DemandesMaximumParFenetre} codes par quart d'heure : réessayez plus tard.");

    public static readonly Error OtpExpire = Error.Conflict("otp.expire", "Le code a expiré : demandez-en un nouveau.");

    public static readonly Error OtpIncorrect = Error.Validation("otp.incorrect", "Le code est incorrect.");

    public static readonly Error OtpBloque = Error.Conflict("otp.bloque", "Trop d'essais : demandez un nouveau code.");

    public static readonly Error OtpDejaUtilise = Error.Conflict("otp.deja-utilise", "Ce code a déjà été utilisé.");

    public static readonly Error SessionInactive = Error.Conflict("session.inactive", "La session n'est plus active : reconnectez-vous.");

    public static readonly Error SessionExpiree = Error.Conflict("session.expiree", "La session a expiré : reconnectez-vous.");

    public static readonly Error JetonReutilise =
        Error.Forbidden("session.jeton-reutilise", "Ce jeton a déjà servi : la session est révoquée par sécurité.");
}
