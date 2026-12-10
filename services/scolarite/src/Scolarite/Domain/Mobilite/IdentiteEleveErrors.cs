using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Mobilite;

public static class IdentiteEleveErrors
{
    public static readonly Error IdentifiantInvalide =
        Error.Validation("identite-eleve.identifiant-invalide", "L'identifiant plateforme a la forme EL-XXXX-XXXX.");

    public static readonly Error DejaScolarise =
        Error.Conflict("identite-eleve.deja-scolarise", "L'élève est encore inscrit dans une école : enregistrez d'abord son départ.");

    public static readonly Error EcoleNonEnCours =
        Error.Conflict("identite-eleve.ecole-non-en-cours", "L'élève n'est pas actuellement dans cette école.");

    public static readonly Error DateIncoherente =
        Error.Validation("identite-eleve.date-incoherente", "Les dates d'arrivée et de départ doivent se suivre dans le temps.");
}
