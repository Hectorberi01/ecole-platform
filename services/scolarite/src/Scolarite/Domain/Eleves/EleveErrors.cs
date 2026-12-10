using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Eleves;

public static class EleveErrors
{
    public static readonly Error NomObligatoire = Error.Validation("eleve.nom-obligatoire", "Le nom de l'élève est obligatoire.");

    public static readonly Error PrenomsObligatoires = Error.Validation("eleve.prenoms-obligatoires", "Les prénoms de l'élève sont obligatoires.");

    public static readonly Error EtatCivilTropLong =
        Error.Validation("eleve.etat-civil-trop-long", $"Le nom, les prénoms et le lieu de naissance font chacun au plus {EtatCivil.LongueurMaximale} caractères.");

    public static readonly Error AgeHorsLimites =
        Error.Validation("eleve.age-hors-limites", $"L'âge de l'élève doit être compris entre {Eleve.AgeMinimal} et {Eleve.AgeMaximal} ans.");

    public static readonly Error ReferenceFichierInvalide =
        Error.Validation("eleve.reference-fichier-invalide", "La référence du fichier est invalide.");

    public static readonly Error LibellePieceInvalide =
        Error.Validation("eleve.libelle-piece-invalide", $"Le libellé d'une pièce est obligatoire ({PieceDossier.LongueurMaximaleLibelle} caractères au plus).");

    public static readonly Error TropDePieces = Error.Conflict("eleve.trop-de-pieces", $"Un dossier compte au plus {Eleve.PiecesMaximum} pièces.");

    public static readonly Error PieceIntrouvable = Error.NotFound("eleve.piece-introuvable", "Cette pièce n'appartient pas au dossier.");

    public static readonly Error TuteurDejaRattache = Error.Conflict("eleve.tuteur-deja-rattache", "Ce tuteur est déjà rattaché à l'élève.");

    public static readonly Error TropDeTuteurs = Error.Conflict("eleve.trop-de-tuteurs", $"Un élève a au plus {Eleve.TuteursMaximum} tuteurs.");

    public static readonly Error TuteurNonRattache = Error.NotFound("eleve.tuteur-non-rattache", "Ce tuteur n'est pas rattaché à l'élève.");

    public static readonly Error ContactPrincipalNonDetachable =
        Error.Conflict("eleve.contact-principal-non-detachable", "Désignez un autre contact principal avant de détacher celui-ci.");
}
