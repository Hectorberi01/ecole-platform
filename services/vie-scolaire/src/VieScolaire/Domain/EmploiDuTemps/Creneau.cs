using BuildingBlocks.Domain;

namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Cours hebdomadaire : jour, horaire, matière, enseignant (UtilisateurId) et salle.</summary>
public sealed class Creneau : Entity<CreneauId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Creneau()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Creneau(CreneauId id, JourSemaine jour, CreneauHoraire horaire, string matiere, Guid enseignant, Salle? salle)
        : base(id)
    {
        Jour = jour;
        Horaire = horaire;
        Matiere = matiere;
        Enseignant = enseignant;
        Salle = salle;
    }

    public JourSemaine Jour { get; private set; }

    public CreneauHoraire Horaire { get; private set; }

    /// <summary>Code matière (MATHS...).</summary>
    public string Matiere { get; private set; }

    public Guid Enseignant { get; private set; }

    public Salle? Salle { get; private set; }

    public bool Chevauche(JourSemaine jour, CreneauHoraire horaire) => Jour == jour && Horaire.Chevauche(horaire);

    internal static Creneau Creer(JourSemaine jour, CreneauHoraire horaire, string matiere, Guid enseignant, Salle? salle) =>
        new(CreneauId.Nouveau(), jour, horaire, matiere.Trim().ToUpperInvariant(), enseignant, salle);
}
