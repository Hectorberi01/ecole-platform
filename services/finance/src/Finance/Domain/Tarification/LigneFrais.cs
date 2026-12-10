using BuildingBlocks.Domain;

namespace Finance.Domain.Tarification;

/// <summary>Frais annuel d'un niveau, payable en une ou plusieurs échéances (tranches).</summary>
public sealed class LigneFrais : Entity<LigneFraisId>
{
    public const int EcheancesMaximum = 10;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private LigneFrais()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private LigneFrais(LigneFraisId id, TypeFrais type, string libelle, Money montant, int nombreEcheances, bool obligatoire)
        : base(id)
    {
        Type = type;
        Libelle = libelle;
        Montant = montant;
        NombreEcheances = nombreEcheances;
        Obligatoire = obligatoire;
    }

    public TypeFrais Type { get; private set; }

    public string Libelle { get; private set; }

    public Money Montant { get; private set; }

    public int NombreEcheances { get; private set; }

    /// <summary>Facultatif : cantine, transport... facturés seulement aux élèves inscrits au service.</summary>
    public bool Obligatoire { get; private set; }

    internal static LigneFrais Creer(TypeFrais type, string libelle, Money montant, int nombreEcheances, bool obligatoire) =>
        new(LigneFraisId.Nouveau(), type, libelle.Trim(), montant, nombreEcheances, obligatoire);
}
