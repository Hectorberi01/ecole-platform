using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Programme;

/// <summary>Matières, coefficients et poids des évaluations d'un niveau (et d'une série) pour une année (EV-01).</summary>
public sealed class PlanEvaluation : AggregateRoot<PlanEvaluationId>, ITenantOwned
{
    private readonly List<MatiereCoefficient> _matieres = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PlanEvaluation()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private PlanEvaluation(PlanEvaluationId id, Guid tenantId, Guid anneeScolaire, string niveau, string? serie, PoidsTypesEvaluation poids)
        : base(id)
    {
        TenantId = tenantId;
        AnneeScolaire = anneeScolaire;
        Niveau = niveau;
        Serie = serie;
        Poids = poids;
    }

    public Guid TenantId { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    /// <summary>Niveau de Scolarite (Sixieme, Terminale...).</summary>
    public string Niveau { get; private set; }

    /// <summary>Série du second cycle (C, D...) ; nulle avant.</summary>
    public string? Serie { get; private set; }

    public PoidsTypesEvaluation Poids { get; private set; }

    public IReadOnlyCollection<MatiereCoefficient> Matieres => _matieres.AsReadOnly();

    public static Result<PlanEvaluation> Creer(EcoleId ecole, Guid anneeScolaire, string niveau, string? serie)
    {
        if (string.IsNullOrWhiteSpace(niveau))
        {
            return ProgrammeErrors.NiveauObligatoire;
        }

        return new PlanEvaluation(PlanEvaluationId.Nouveau(), ecole.Value, anneeScolaire, niveau.Trim(), string.IsNullOrWhiteSpace(serie) ? null : serie.Trim(), PoidsTypesEvaluation.ParDefaut);
    }

    public Coefficient? CoefficientDe(CodeMatiere code) => _matieres.SingleOrDefault(m => m.Code == code)?.Coefficient;

    public Result AjouterMatiere(CodeMatiere code, string libelle, Coefficient coefficient, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(coefficient);
        if (string.IsNullOrWhiteSpace(libelle))
        {
            return Result.Failure(ProgrammeErrors.LibelleObligatoire);
        }

        if (_matieres.Any(m => m.Code == code))
        {
            return Result.Failure(ProgrammeErrors.MatiereEnDouble);
        }

        _matieres.Add(MatiereCoefficient.Creer(code, libelle, coefficient));
        return Modifie(temps);
    }

    public Result ChangerCoefficient(CodeMatiere code, Coefficient coefficient, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(coefficient);
        var matiere = _matieres.SingleOrDefault(m => m.Code == code);
        if (matiere is null)
        {
            return Result.Failure(ProgrammeErrors.MatiereIntrouvable);
        }

        matiere.Changer(coefficient);
        return Modifie(temps);
    }

    public Result RetirerMatiere(CodeMatiere code, TimeProvider temps) =>
        _matieres.RemoveAll(m => m.Code == code) == 0 ? Result.Failure(ProgrammeErrors.MatiereIntrouvable) : Modifie(temps);

    public Result DefinirPoids(PoidsTypesEvaluation poids, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(poids);
        Poids = poids;
        return Modifie(temps);
    }

    private Result Modifie(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        Raise(new PlanEvaluationModifie(Id, AnneeScolaire, Niveau, Serie, temps.GetUtcNow()));
        return Result.Success();
    }
}
