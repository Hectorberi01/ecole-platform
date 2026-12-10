namespace Scolarite.Application.Echanges;

/// <summary>Valeurs de LienFamilial acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum LienFamilialDto
{
    Pere,
    Mere,
    TuteurLegal,
    GrandParent,
    OncleOuTante,
    Autre,
}
