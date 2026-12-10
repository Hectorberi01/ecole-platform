using BuildingBlocks.Domain;

namespace VieScolaire.Domain.CahierDeTextes;

public sealed class Devoir : Entity<DevoirId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Devoir()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Devoir(DevoirId id, string consigne, DateRemise remise)
        : base(id)
    {
        Consigne = consigne;
        Remise = remise;
    }

    public string Consigne { get; private set; }

    public DateRemise Remise { get; private set; }

    internal static Devoir Creer(string consigne, DateRemise remise) => new(DevoirId.Nouveau(), consigne.Trim(), remise);
}
