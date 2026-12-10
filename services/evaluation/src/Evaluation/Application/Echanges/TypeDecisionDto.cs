namespace Evaluation.Application.Echanges;

/// <summary>Valeurs de TypeDecision acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum TypeDecisionDto
{
    Felicitations,
    Encouragements,
    TableauDHonneur,
    Avertissement,
    Blame,
    Passage,
    Redoublement,
    Exclusion,
}
