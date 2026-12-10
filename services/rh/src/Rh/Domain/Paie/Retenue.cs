using BuildingBlocks.Domain;

namespace Rh.Domain.Paie;

/// <summary>Somme retirée du brut (absence non justifiée, cotisation...).</summary>
public sealed class Retenue : Entity<RetenueId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Retenue()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Retenue(RetenueId id, string libelle, Money montant)
        : base(id)
    {
        Libelle = libelle;
        Montant = montant;
    }

    public string Libelle { get; private set; }

    public Money Montant { get; private set; }

    internal static Retenue Creer(string libelle, Money montant) => new(RetenueId.Nouveau(), libelle.Trim(), montant);
}
