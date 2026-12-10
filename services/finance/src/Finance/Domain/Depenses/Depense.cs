using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Depenses;

/// <summary>Sortie d'argent de l'école (FI-06) ; une fois enregistrée, elle ne change pas.</summary>
public sealed class Depense : AggregateRoot<DepenseId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Depense()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Depense(DepenseId id, Guid tenantId, CategorieDepense categorie, string libelle, Money montant, DateOnly date, FournisseurId? fournisseur, Justificatif? justificatif)
        : base(id)
    {
        TenantId = tenantId;
        Categorie = categorie;
        Libelle = libelle;
        Montant = montant;
        Date = date;
        Fournisseur = fournisseur;
        Justificatif = justificatif;
    }

    public Guid TenantId { get; private set; }

    public CategorieDepense Categorie { get; private set; }

    public string Libelle { get; private set; }

    public Money Montant { get; private set; }

    public DateOnly Date { get; private set; }

    public FournisseurId? Fournisseur { get; private set; }

    public Justificatif? Justificatif { get; private set; }

    public static Result<Depense> Enregistrer(
        EcoleId ecole, CategorieDepense categorie, string libelle, Money montant, DateOnly date, FournisseurId? fournisseur, Justificatif? justificatif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(libelle))
        {
            return DepensesErrors.LibelleObligatoire;
        }

        if (montant.Amount <= 0 || montant.Currency != Money.Xof)
        {
            return DepensesErrors.MontantInvalide;
        }

        var maintenant = temps.GetUtcNow();
        if (date > DateOnly.FromDateTime(maintenant.UtcDateTime))
        {
            return DepensesErrors.DateFuture;
        }

        var depense = new Depense(DepenseId.Nouveau(), ecole.Value, categorie, libelle.Trim(), montant, date, fournisseur, justificatif);
        depense.Raise(new DepenseEnregistree(depense.Id, categorie, montant, date, maintenant));
        return depense;
    }
}
