using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

/// <summary>Ex. « Abonnement Essentiel 2026-2027 », 312 élèves × 3 000 XOF.</summary>
public sealed class LigneFacture : Entity<LigneFactureId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private LigneFacture()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private LigneFacture(LigneFactureId id, string libelle, int quantite, Money prixUnitaire)
        : base(id)
    {
        Libelle = libelle;
        Quantite = quantite;
        PrixUnitaire = prixUnitaire;
    }

    public string Libelle { get; private set; }

    public int Quantite { get; private set; }

    public Money PrixUnitaire { get; private set; }

    public Money Total => new(checked(PrixUnitaire.Amount * Quantite), PrixUnitaire.Currency);

    internal static LigneFacture Creer(string libelle, int quantite, Money prixUnitaire) => new(LigneFactureId.Nouveau(), libelle.Trim(), quantite, prixUnitaire);
}
