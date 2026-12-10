namespace Rh.Application.Echanges;

/// <summary>Valeurs de TypeContrat acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum TypeContratDto
{
    Titulaire,
    Cdd,
    Vacataire,
}
