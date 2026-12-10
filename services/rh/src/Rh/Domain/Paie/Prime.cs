using BuildingBlocks.Domain;

namespace Rh.Domain.Paie;

/// <summary>Somme ajoutée au salaire de base (prime de rendement, heures supplémentaires...).</summary>
public sealed class Prime : Entity<PrimeId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Prime()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Prime(PrimeId id, string libelle, Money montant)
        : base(id)
    {
        Libelle = libelle;
        Montant = montant;
    }

    public string Libelle { get; private set; }

    public Money Montant { get; private set; }

    internal static Prime Creer(string libelle, Money montant) => new(PrimeId.Nouveau(), libelle.Trim(), montant);
}
