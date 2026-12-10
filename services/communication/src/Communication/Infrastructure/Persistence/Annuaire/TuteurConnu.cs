namespace Communication.Infrastructure.Persistence.Annuaire;

/// <summary>Tuteur d'un élève et son compte parent s'il existe (scolarite.eleve.v1, identite.utilisateur.v1).</summary>
internal sealed class TuteurConnu(Guid eleve, Guid tuteur, string nom, string telephone)
{
    public Guid Eleve { get; private set; } = eleve;

    public Guid Tuteur { get; private set; } = tuteur;

    public string Nom { get; set; } = nom;

    public string Telephone { get; set; } = telephone;

    public Guid? Utilisateur { get; set; }
}
