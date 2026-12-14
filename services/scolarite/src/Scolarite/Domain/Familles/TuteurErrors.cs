using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Familles;

public static class TuteurErrors
{
    public static readonly Error NomObligatoire = Error.Validation("tuteur.nom-obligatoire", "Le nom du tuteur est obligatoire.");

    public static readonly Error PrenomsObligatoires = Error.Validation("tuteur.prenoms-obligatoires", "Les prénoms du tuteur sont obligatoires.");

    public static readonly Error IdentiteTropLongue =
        Error.Validation("tuteur.identite-trop-longue", $"Le nom et les prénoms font chacun au plus {Tuteur.LongueurMaximaleIdentite} caractères.");

    public static readonly Error TelephoneInvalide = Error.Validation("tuteur.telephone-invalide", "Le numéro de téléphone est invalide.");

    public static readonly Error TelephoneDejaUtilise =
        Error.Conflict("tuteur.telephone-deja-utilise", "Ce numéro est déjà celui d'un autre tuteur de l'école : rattachez directement ce tuteur à l'élève.");

    public static readonly Error ContactUrgenceSansNom = Error.Validation("tuteur.contact-urgence-sans-nom", "Le contact d'urgence a un nom.");

    public static readonly Error ContactUrgenceIdentique =
        Error.Validation("tuteur.contact-urgence-identique", "Le contact d'urgence doit avoir un autre numéro que le tuteur.");
}
