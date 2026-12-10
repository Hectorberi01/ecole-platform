namespace Administratif.Application.Echanges;

/// <summary>Valeurs de NatureElement acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum NatureElementDto
{
    Inscription,
    Bulletin,
    DecisionConseil,
    Document,
    Transfert,
    Sortie,
}
