using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Paie;

public static class PaieErrors
{
    public static readonly Error MoisInvalide = Error.Validation("paie.mois-invalide", "Le mois de paie est invalide.");

    public static readonly Error PaieFigee = Error.Conflict("paie.figee", "Une paie validée est figée (RH-04).");

    public static readonly Error BulletinEnDouble = Error.Conflict("paie.bulletin-en-double", "L'employé a déjà un bulletin pour ce mois.");

    public static readonly Error BulletinIntrouvable = Error.NotFound("paie.bulletin-introuvable", "L'employé n'a pas de bulletin ce mois-ci.");

    public static readonly Error MontantInvalide = Error.Validation("paie.montant-invalide", "Le montant est strictement positif, en XOF, avec un libellé.");

    public static readonly Error ElementIntrouvable = Error.NotFound("paie.element-introuvable", "Prime ou retenue introuvable sur ce bulletin.");

    public static readonly Error PlafondAvanceDepasse = Error.Conflict("paie.plafond-avance-depasse", "Les avances du mois dépassent le plafond autorisé.");

    public static readonly Error PlafondInvalide = Error.Validation("paie.plafond-invalide", "Le plafond d'avance est un pourcentage du salaire de base.");

    public static readonly Error NetNegatif = Error.Conflict("paie.net-negatif", "Un bulletin a un net à payer négatif.");

    public static readonly Error AucunBulletin = Error.Conflict("paie.aucun-bulletin", "La période n'a aucun bulletin.");

    public static Error TransitionInterdite(StatutPaie depuis, StatutPaie vers) =>
        Error.Conflict("paie.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
