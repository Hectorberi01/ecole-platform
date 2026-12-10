using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Tarification;

public static class TarificationErrors
{
    public static readonly Error NiveauObligatoire = Error.Validation("grille.niveau-obligatoire", "Le niveau de la grille est obligatoire.");

    public static readonly Error LigneInvalide =
        Error.Validation("grille.ligne-invalide", $"Un frais a un libellé, un montant positif en XOF et de 1 à {LigneFrais.EcheancesMaximum} échéances.");

    public static readonly Error InscriptionEnUneFois = Error.Validation("grille.inscription-en-une-fois", "Les frais d'inscription se paient en une seule échéance.");

    public static readonly Error FraisEnDouble = Error.Conflict("grille.frais-en-double", "La grille a déjà un frais de ce type.");

    public static readonly Error ReductionEnDouble = Error.Conflict("grille.reduction-en-double", "La grille a déjà une réduction de ce type.");

    public static readonly Error ReductionInvalide =
        Error.Validation("grille.reduction-invalide", "Une réduction vise au moins un type de frais, jamais l'inscription ; le rang de fratrie commence à 2.");

    public static readonly Error SansFraisDInscription = Error.Conflict("grille.sans-frais-d-inscription", "Une grille publiée contient les frais d'inscription.");

    public static readonly Error GrillePubliee = Error.Conflict("grille.publiee", "Une grille publiée ne change plus : créez la grille de l'année suivante.");

    public static readonly Error ElementIntrouvable = Error.NotFound("grille.element-introuvable", "Ce frais ou cette réduction n'existe pas.");
}
