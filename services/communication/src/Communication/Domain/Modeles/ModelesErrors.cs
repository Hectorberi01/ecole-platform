using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Modeles;

public static class ModelesErrors
{
    public static readonly Error ContenuInvalide =
        Error.Validation("modele.contenu-invalide", $"Le contenu fait de 1 à {ContenuModele.LongueurMaximale} caractères, variables écrites {{{{nom_variable}}}}.");

    public static Error VariableManquante(string variable) =>
        Error.Validation("modele.variable-manquante", $"La variable « {variable} » n'a pas de valeur.");
}
