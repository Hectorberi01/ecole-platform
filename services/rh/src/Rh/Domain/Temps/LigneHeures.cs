using BuildingBlocks.Domain;

namespace Rh.Domain.Temps;

/// <summary>Séance effectuée (événement SeanceEffectuee de Vie scolaire) comptée pour la paie du vacataire.</summary>
public sealed class LigneHeures : Entity<LigneHeuresId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private LigneHeures()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private LigneHeures(LigneHeuresId id, Guid seance, DateOnly date, Guid classe, HeuresEffectuees duree)
        : base(id)
    {
        Seance = seance;
        Date = date;
        Classe = classe;
        Duree = duree;
    }

    /// <summary>SeanceId de Vie scolaire : une séance n'est comptée qu'une fois.</summary>
    public Guid Seance { get; private set; }

    public DateOnly Date { get; private set; }

    public Guid Classe { get; private set; }

    public HeuresEffectuees Duree { get; private set; }

    internal static LigneHeures Creer(Guid seance, DateOnly date, Guid classe, HeuresEffectuees duree) =>
        new(LigneHeuresId.Nouveau(), seance, date, classe, duree);
}
