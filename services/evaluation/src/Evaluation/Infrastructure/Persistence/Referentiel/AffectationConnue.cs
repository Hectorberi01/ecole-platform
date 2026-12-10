namespace Evaluation.Infrastructure.Persistence.Referentiel;

/// <summary>Droit de saisie d'un enseignant (rh.affectation.v1).</summary>
internal sealed class AffectationConnue(Guid id, Guid? utilisateur, Guid classe, string matiere)
{
    public Guid Id { get; private set; } = id;

    public Guid? Utilisateur { get; private set; } = utilisateur;

    public Guid Classe { get; private set; } = classe;

    public string Matiere { get; private set; } = matiere;
}
