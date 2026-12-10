using BuildingBlocks.Domain;

namespace VieScolaire.Domain.Presences;

/// <summary>Appel d'une séance (dans l'agrégat Seance) : refait autant que nécessaire, puis validé et figé.</summary>
public sealed class Appel : Entity<Guid>
{
    private readonly List<PresenceEleve> _presences;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Appel()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Appel(Guid id, Guid auteur, DateTimeOffset faitLe, List<PresenceEleve> presences)
        : base(id)
    {
        Auteur = auteur;
        FaitLe = faitLe;
        _presences = presences;
    }

    /// <summary>Enseignant ou surveillant (UtilisateurId).</summary>
    public Guid Auteur { get; private set; }

    public DateTimeOffset FaitLe { get; private set; }

    public DateTimeOffset? ValideLe { get; private set; }

    public bool EstValide => ValideLe is not null;

    public IReadOnlyCollection<PresenceEleve> Presences => _presences.AsReadOnly();

    public IReadOnlyCollection<Guid> Absents => _presences.Where(p => p.Etat == EtatPresence.Absent).Select(p => p.Id).ToList();

    internal static Appel Creer(Guid auteur, DateTimeOffset faitLe, List<PresenceEleve> presences) => new(Guid.CreateVersion7(), auteur, faitLe, presences);

    internal void Valider(DateTimeOffset valideLe) => ValideLe = valideLe;
}
