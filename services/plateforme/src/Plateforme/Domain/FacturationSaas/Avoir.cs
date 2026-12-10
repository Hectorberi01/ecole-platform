using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

/// <summary>Réduction accordée après émission (geste commercial, erreur d'effectif) : diminue le reste dû.</summary>
public sealed class Avoir : Entity<AvoirId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Avoir()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Avoir(AvoirId id, Money montant, string motif, DateTimeOffset accordeLe)
        : base(id)
    {
        Montant = montant;
        Motif = motif;
        AccordeLe = accordeLe;
    }

    public Money Montant { get; private set; }

    public string Motif { get; private set; }

    public DateTimeOffset AccordeLe { get; private set; }

    internal static Avoir Creer(Money montant, string motif, DateTimeOffset accordeLe) => new(AvoirId.Nouveau(), montant, motif.Trim(), accordeLe);
}
