using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Facturation;

public static class FacturationErrors
{
    public static readonly Error FraisFacultatifInvalide =
        Error.Validation("echeancier.frais-facultatif-invalide", "Seuls les frais facultatifs de la grille de l'élève peuvent être choisis.");

    public static readonly Error AucunFrais = Error.Validation("echeancier.aucun-frais", "Un échéancier contient au moins un frais à payer.");

    public static readonly Error DatesInsuffisantes =
        Error.Validation("echeancier.dates-insuffisantes", "Il faut une date limite par tranche, dans l'ordre chronologique.");

    public static readonly Error EcheanceIntrouvable = Error.NotFound("echeancier.echeance-introuvable", "Cette échéance n'existe pas.");

    public static readonly Error ImputationInvalide =
        Error.Validation("echeancier.imputation-invalide", "Le montant imputé est positif et ne dépasse pas le reste de l'échéance.");

    public static readonly Error EcheanceFermee = Error.Conflict("echeancier.echeance-fermee", "L'échéance est soldée ou annulée.");

    public static readonly Error RetraitInvalide = Error.Validation("echeancier.retrait-invalide", "On ne retire pas plus que ce qui a été imputé.");

    public static readonly Error MotifObligatoire = Error.Validation("echeancier.motif-obligatoire", "Le motif de la réduction est obligatoire.");

    public static readonly Error ReductionInvalide =
        Error.Validation("echeancier.reduction-invalide", "La réduction est positive et ne dépasse pas le reste dû du frais.");
}
