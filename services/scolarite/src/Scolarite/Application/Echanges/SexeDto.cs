namespace Scolarite.Application.Echanges;

/// <summary>Valeurs de Sexe acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum SexeDto
{
    Masculin,
    Feminin,
}
