namespace VieScolaire.Infrastructure.Persistence.Referentiel;

/// <summary>Affectation d'un enseignant (rh.affectation.v1) : compte et employé.</summary>
internal sealed class AffectationConnue(Guid id, Guid employe, Guid? utilisateur, Guid classe, string matiere)
{
    public Guid Id { get; private set; } = id;

    public Guid Employe { get; private set; } = employe;

    public Guid? Utilisateur { get; private set; } = utilisateur;

    public Guid Classe { get; private set; } = classe;

    public string Matiere { get; private set; } = matiere;
}
