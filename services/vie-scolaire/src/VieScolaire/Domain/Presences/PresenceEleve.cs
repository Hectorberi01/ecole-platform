using BuildingBlocks.Domain;

namespace VieScolaire.Domain.Presences;

/// <summary>État d'un élève (EleveId de Scolarite) à l'appel.</summary>
public sealed class PresenceEleve : Entity<Guid>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PresenceEleve()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private PresenceEleve(Guid eleve, EtatPresence etat, MinutesRetard? retard)
        : base(eleve)
    {
        Etat = etat;
        Retard = retard;
    }

    public EtatPresence Etat { get; private set; }

    internal void MarquerRetard(MinutesRetard retard)
    {
        Etat = EtatPresence.Retard;
        Retard = retard;
    }

    public MinutesRetard? Retard { get; private set; }

    internal static PresenceEleve Creer(Guid eleve, EtatPresence etat, MinutesRetard? retard) => new(eleve, etat, retard);
}
