using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Recouvrement;

public static class RecouvrementErrors
{
    public static readonly Error DossierIntrouvable = Error.NotFound("relance.introuvable", "Ce dossier de relance n'existe pas.");

    public static readonly Error DossierClos = Error.Conflict("relance.close", "L'impayé est réglé : le dossier de relance est clos.");

    public static readonly Error PromesseInvalide = Error.Validation("relance.promesse-invalide", "Une promesse de paiement suit un appel abouti et tombe dans les 60 prochains jours.");

    public static readonly Error NoteTropLongue = Error.Validation("relance.note-trop-longue", "La note fait 500 caractères au plus.");

    public static readonly Error CourrierPremature = Error.Conflict("relance.courrier-premature", "La mise en demeure vient après l'appel : le dossier n'a pas encore atteint ce palier.");

    public static readonly Error SmsTropRapproche = Error.Conflict("relance.sms-trop-rapproche", "Un SMS est déjà parti il y a moins de 48 heures.");
}
