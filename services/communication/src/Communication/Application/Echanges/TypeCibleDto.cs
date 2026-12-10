namespace Communication.Application.Echanges;

/// <summary>Valeurs de TypeCible acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum TypeCibleDto
{
    Ecole,
    Classes,
    Parents,
    Personnel,
}
