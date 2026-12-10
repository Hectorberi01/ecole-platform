using BuildingBlocks.Domain;

namespace Rh.Domain.Paie;

/// <summary>Somme versée avant la paie, déduite du net du mois.</summary>
public sealed class Avance : Entity<AvanceId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Avance()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Avance(AvanceId id, Money montant, DateOnly versee)
        : base(id)
    {
        Montant = montant;
        Versee = versee;
    }

    public Money Montant { get; private set; }

    public DateOnly Versee { get; private set; }

    internal static Avance Creer(Money montant, DateOnly versee) => new(AvanceId.Nouveau(), montant, versee);
}
