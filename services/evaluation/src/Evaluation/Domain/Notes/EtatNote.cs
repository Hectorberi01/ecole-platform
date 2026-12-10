namespace Evaluation.Domain.Notes;

/// <summary>Saisie : modifiable par l'enseignant. Publiee : visible des parents. Verrouillee : bulletin validé, modification sur demande au censeur.</summary>
public enum EtatNote
{
    Saisie,
    Publiee,
    Verrouillee,
}
