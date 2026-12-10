using BuildingBlocks.Domain.Results;

namespace Finance.Domain.GrandLivre;

public static class GrandLivreErrors
{
    public static readonly Error CompteInvalide = Error.Validation("ecriture.compte-invalide", "Un compte SYSCOHADA a de 2 à 10 chiffres et commence par 1 à 9.");

    public static readonly Error LibelleObligatoire = Error.Validation("ecriture.libelle-obligatoire", "Le libellé de l'écriture est obligatoire.");

    public static readonly Error LignesInsuffisantes = Error.Validation("ecriture.lignes-insuffisantes", "Une écriture a au moins une ligne au débit et une au crédit.");

    public static readonly Error MontantInvalide = Error.Validation("ecriture.montant-invalide", "Chaque ligne a un montant strictement positif dans la même devise.");

    public static readonly Error Desequilibree = Error.Validation("ecriture.desequilibree", "Le total des débits doit égaler le total des crédits.");
}
