using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Tarification;

/// <summary>Frais et réductions d'un niveau pour une année (FI-01). Brouillon modifiable, puis publiée et figée.</summary>
public sealed class GrilleTarifaire : AggregateRoot<GrilleTarifaireId>, ITenantOwned
{
    private readonly List<LigneFrais> _frais = [];
    private readonly List<RegleReduction> _reductions = [];

    private GrilleTarifaire(GrilleTarifaireId id, Guid tenantId, Guid anneeScolaire, string niveau)
        : base(id)
    {
        TenantId = tenantId;
        AnneeScolaire = anneeScolaire;
        Niveau = niveau;
    }

    public Guid TenantId { get; private set; }

    /// <summary>AnneeScolaireId de Scolarite.</summary>
    public Guid AnneeScolaire { get; private set; }

    /// <summary>Niveau de Scolarite (Sixieme, Terminale...).</summary>
    public string Niveau { get; private set; }

    public DateTimeOffset? PublieeLe { get; private set; }

    public bool EstPubliee => PublieeLe is not null;

    public IReadOnlyCollection<LigneFrais> Frais => _frais.AsReadOnly();

    public IReadOnlyCollection<RegleReduction> Reductions => _reductions.AsReadOnly();

    public Money TotalObligatoire => _frais.Where(f => f.Obligatoire).Aggregate(Money.Zero(), (total, f) => total + f.Montant);

    public static Result<GrilleTarifaire> Creer(EcoleId ecole, Guid anneeScolaire, string niveau)
    {
        if (string.IsNullOrWhiteSpace(niveau))
        {
            return TarificationErrors.NiveauObligatoire;
        }

        return new GrilleTarifaire(GrilleTarifaireId.Nouveau(), ecole.Value, anneeScolaire, niveau.Trim());
    }

    public Result AjouterFrais(TypeFrais type, string libelle, Money montant, int nombreEcheances, bool obligatoire = true)
    {
        if (EstPubliee)
        {
            return Result.Failure(TarificationErrors.GrillePubliee);
        }

        if (string.IsNullOrWhiteSpace(libelle) || montant.Amount <= 0 || montant.Currency != Money.Xof || nombreEcheances is < 1 or > LigneFrais.EcheancesMaximum)
        {
            return Result.Failure(TarificationErrors.LigneInvalide);
        }

        if (type == TypeFrais.Inscription && (nombreEcheances != 1 || !obligatoire))
        {
            return Result.Failure(TarificationErrors.InscriptionEnUneFois);
        }

        if (_frais.Any(f => f.Type == type))
        {
            return Result.Failure(TarificationErrors.FraisEnDouble);
        }

        _frais.Add(LigneFrais.Creer(type, libelle, montant, nombreEcheances, obligatoire));
        return Result.Success();
    }

    /// <summary>Brouillon ressaisi en entier (PUT) : frais et réductions sont remplacés.</summary>
    public Result Vider()
    {
        if (EstPubliee)
        {
            return Result.Failure(TarificationErrors.GrillePubliee);
        }

        _frais.Clear();
        _reductions.Clear();
        return Result.Success();
    }

    public Result RetirerFrais(TypeFrais type)
    {
        if (EstPubliee)
        {
            return Result.Failure(TarificationErrors.GrillePubliee);
        }

        return _frais.RemoveAll(f => f.Type == type) == 0 ? Result.Failure(TarificationErrors.ElementIntrouvable) : Result.Success();
    }

    /// <summary>Les frais d'inscription ne sont jamais réduits.</summary>
    public Result AjouterReduction(TypeReduction type, Pourcentage taux, IEnumerable<TypeFrais> fraisConcernes, int rangMinimal = 1)
    {
        ArgumentNullException.ThrowIfNull(taux);
        ArgumentNullException.ThrowIfNull(fraisConcernes);
        if (EstPubliee)
        {
            return Result.Failure(TarificationErrors.GrillePubliee);
        }

        var frais = fraisConcernes.Distinct().ToList();
        var rangValide = type == TypeReduction.Fratrie ? rangMinimal >= 2 : rangMinimal == 1;
        if (frais.Count == 0 || frais.Contains(TypeFrais.Inscription) || !rangValide)
        {
            return Result.Failure(TarificationErrors.ReductionInvalide);
        }

        if (_reductions.Any(r => r.Type == type))
        {
            return Result.Failure(TarificationErrors.ReductionEnDouble);
        }

        _reductions.Add(RegleReduction.Creer(type, taux, frais, rangMinimal));
        return Result.Success();
    }

    public Result Publier(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (EstPubliee)
        {
            return Result.Failure(TarificationErrors.GrillePubliee);
        }

        if (!_frais.Any(f => f.Type == TypeFrais.Inscription))
        {
            return Result.Failure(TarificationErrors.SansFraisDInscription);
        }

        PublieeLe = temps.GetUtcNow();
        Raise(new GrilleTarifairePubliee(Id, AnneeScolaire, Niveau, TotalObligatoire, PublieeLe.Value));
        return Result.Success();
    }
}
