namespace Finance.Application.Echanges;

/// <summary>Valeurs de TypeFrais acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum TypeFraisDto
{
    Inscription,
    Scolarite,
    Cantine,
    Transport,
    Tenue,
    Fournitures,
    Examen,
    Autre,
}
