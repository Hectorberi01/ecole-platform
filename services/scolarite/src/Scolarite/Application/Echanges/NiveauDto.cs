namespace Scolarite.Application.Echanges;

/// <summary>Valeurs de Niveau acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum NiveauDto
{
    Maternelle1,
    Maternelle2,
    CI,
    CP,
    CE1,
    CE2,
    CM1,
    CM2,
    Sixieme,
    Cinquieme,
    Quatrieme,
    Troisieme,
    Seconde,
    Premiere,
    Terminale,
}
