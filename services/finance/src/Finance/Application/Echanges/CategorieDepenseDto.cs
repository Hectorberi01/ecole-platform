namespace Finance.Application.Echanges;

/// <summary>Valeurs de CategorieDepense acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum CategorieDepenseDto
{
    Fournitures,
    Entretien,
    Energie,
    Loyer,
    Transport,
    Alimentation,
    Equipement,
    Communication,
    Salaires,
    Autre,
}
