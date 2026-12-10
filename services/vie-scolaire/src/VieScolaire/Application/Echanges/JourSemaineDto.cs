namespace VieScolaire.Application.Echanges;

/// <summary>Valeurs de JourSemaine acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum JourSemaineDto
{
    Lundi,
    Mardi,
    Mercredi,
    Jeudi,
    Vendredi,
    Samedi,
}
