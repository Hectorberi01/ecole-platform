using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Personnel;

public static class PersonnelErrors
{
    public static readonly Error IdentiteObligatoire = Error.Validation("employe.identite-obligatoire", "Nom et prénoms sont obligatoires (100 caractères au plus).");

    public static readonly Error EmployeSorti = Error.Conflict("employe.sorti", "L'employé a quitté l'école.");

    public static readonly Error PosteDejaOccupe = Error.Conflict("employe.poste-deja-occupe", "L'employé occupe déjà ce poste.");

    public static readonly Error PosteIntrouvable = Error.NotFound("employe.poste-introuvable", "Ce poste n'est pas en cours pour cet employé.");

    public static readonly Error DateIncoherente = Error.Validation("employe.date-incoherente", "La date est antérieure au début du poste ou à l'embauche.");

    public static readonly Error DernierPoste = Error.Conflict("employe.dernier-poste", "Un employé actif garde au moins un poste : enregistrez plutôt sa sortie.");
}
