using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Preferences;

public static class PreferencesErrors
{
    public static readonly Error EvenementObligatoire =
        Error.Validation("preferences.evenement-obligatoire", "Le code de connexion (OTP) ne se désactive pas.");

    public static readonly Error DejaDesinscrit = Error.Conflict("preferences.deja-desinscrit", "Le destinataire est déjà désinscrit de ce canal pour cet événement.");

    public static readonly Error PasDesinscrit = Error.NotFound("preferences.pas-desinscrit", "Aucune désinscription ne correspond.");
}
