using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Depenses;

public static class DepensesErrors
{
    public static readonly Error NomObligatoire = Error.Validation("fournisseur.nom-obligatoire", "Le nom du fournisseur est obligatoire.");

    public static readonly Error LibelleObligatoire = Error.Validation("depense.libelle-obligatoire", "Le libellé de la dépense est obligatoire.");

    public static readonly Error MontantInvalide = Error.Validation("depense.montant-invalide", "Le montant est strictement positif, en XOF.");

    public static readonly Error DateFuture = Error.Validation("depense.date-future", "Une dépense n'est pas datée dans le futur.");

    public static readonly Error JustificatifInvalide = Error.Validation("depense.justificatif-invalide", "La référence du justificatif est invalide.");

    public static readonly Error PlafondInvalide = Error.Validation("budget.plafond-invalide", "Un plafond est positif ou nul, en XOF.");

    public static readonly Error CategorieSansPlafond = Error.NotFound("budget.categorie-sans-plafond", "Le budget n'a pas de plafond pour cette catégorie.");

    public static readonly Error DejaComptee = Error.Conflict("budget.deja-comptee", "Cette dépense est déjà comptée dans le budget.");
}
