using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.CahierDeTextes;

public static class CahierDeTextesErrors
{
    public static readonly Error ContenuInvalide = Error.Validation("cahier.contenu-invalide", "Le contenu de la séance fait de 3 à 4000 caractères.");

    public static readonly Error ConsigneInvalide = Error.Validation("cahier.consigne-invalide", "La consigne du devoir fait de 3 à 2000 caractères.");

    public static readonly Error DateRemiseInvalide = Error.Validation("cahier.date-remise-invalide", "Un devoir se rend après la séance où il est donné.");

    public static readonly Error PasLAuteur = Error.Forbidden("cahier.pas-l-auteur", "Seul l'enseignant qui a rempli le cahier le modifie.");
}
