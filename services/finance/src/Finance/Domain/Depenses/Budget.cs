using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Depenses;

/// <summary>Plafonds de dépenses par catégorie pour une année ; BudgetDepasse est levé au premier dépassement d'une catégorie.</summary>
public sealed class Budget : AggregateRoot<BudgetId>, ITenantOwned
{
    private readonly Dictionary<CategorieDepense, Money> _plafonds = [];
    private readonly Dictionary<CategorieDepense, Money> _consomme = [];
    private readonly HashSet<DepenseId> _depenses = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Budget()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Budget(BudgetId id, Guid tenantId, Guid anneeScolaire)
        : base(id)
    {
        TenantId = tenantId;
        AnneeScolaire = anneeScolaire;
    }

    public Guid TenantId { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    public IReadOnlyDictionary<CategorieDepense, Money> Plafonds => _plafonds.AsReadOnly();

    public IReadOnlyDictionary<CategorieDepense, Money> Consomme => _consomme.AsReadOnly();

    public static Budget Creer(EcoleId ecole, Guid anneeScolaire) => new(BudgetId.Nouveau(), ecole.Value, anneeScolaire);

    public Result FixerPlafond(CategorieDepense categorie, Money plafond)
    {
        if (plafond.Amount < 0 || plafond.Currency != Money.Xof)
        {
            return Result.Failure(DepensesErrors.PlafondInvalide);
        }

        _plafonds[categorie] = plafond;
        return Result.Success();
    }

    public Result Compter(Depense depense, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(depense);
        ArgumentNullException.ThrowIfNull(temps);
        if (depense.TenantId != TenantId)
        {
            throw new ArgumentException("La dépense doit être de la même école.", nameof(depense));
        }

        if (!_plafonds.TryGetValue(depense.Categorie, out var plafond))
        {
            return Result.Failure(DepensesErrors.CategorieSansPlafond);
        }

        if (!_depenses.Add(depense.Id))
        {
            return Result.Failure(DepensesErrors.DejaComptee);
        }

        var avant = _consomme.GetValueOrDefault(depense.Categorie, Money.Zero());
        var apres = avant + depense.Montant;
        _consomme[depense.Categorie] = apres;
        if (avant.Amount <= plafond.Amount && apres.Amount > plafond.Amount)
        {
            Raise(new BudgetDepasse(Id, depense.Categorie, plafond, apres, temps.GetUtcNow()));
        }

        return Result.Success();
    }
}
