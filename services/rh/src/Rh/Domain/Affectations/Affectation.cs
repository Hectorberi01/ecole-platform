using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Domain.Personnel;

namespace Rh.Domain.Affectations;

/// <summary>Enseignant × classe × matière pour une année (RH-01) : donne le droit de saisir les notes (EV-02).</summary>
public sealed class Affectation : AggregateRoot<AffectationId>, ITenantOwned
{
    private Affectation(AffectationId id, Guid tenantId, EmployeId enseignant, Guid classe, string matiere, Guid anneeScolaire)
        : base(id)
    {
        TenantId = tenantId;
        Enseignant = enseignant;
        Classe = classe;
        Matiere = matiere;
        AnneeScolaire = anneeScolaire;
    }

    public Guid TenantId { get; private set; }

    public EmployeId Enseignant { get; private set; }

    /// <summary>ClasseId de Scolarite.</summary>
    public Guid Classe { get; private set; }

    /// <summary>Code matière partagé avec Evaluation (MATHS, FRANCAIS...).</summary>
    public string Matiere { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    public bool EstRetiree { get; private set; }

    /// <summary>affectationsDeLaClasse : affectations existantes de la classe, pour refuser deux enseignants sur la même matière.</summary>
    public static Result<Affectation> Affecter(
        Employe enseignant, Guid classe, string matiere, Guid anneeScolaire, IReadOnlyCollection<Affectation> affectationsDeLaClasse, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(enseignant);
        ArgumentNullException.ThrowIfNull(affectationsDeLaClasse);
        ArgumentNullException.ThrowIfNull(temps);
        if (!enseignant.EstActif || !enseignant.Occupe(TypePoste.Enseignant))
        {
            return AffectationsErrors.PasEnseignant;
        }

        var code = (matiere ?? string.Empty).Trim().ToUpperInvariant();
        if (code.Length is < 2 or > 20 || !code.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
        {
            return AffectationsErrors.MatiereInvalide;
        }

        if (affectationsDeLaClasse.Any(a => !a.EstRetiree && a.Classe == classe && a.Matiere == code && a.AnneeScolaire == anneeScolaire))
        {
            return AffectationsErrors.MatiereDejaPourvue;
        }

        var affectation = new Affectation(AffectationId.Nouveau(), enseignant.TenantId, enseignant.Id, classe, code, anneeScolaire);
        affectation.Raise(new EnseignantAffecte(affectation.Id, enseignant.Id, enseignant.Utilisateur, classe, code, anneeScolaire, temps.GetUtcNow()));
        return affectation;
    }

    public Result Retirer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (EstRetiree)
        {
            return Result.Failure(AffectationsErrors.DejaRetiree);
        }

        EstRetiree = true;
        Raise(new AffectationRetiree(Id, Enseignant, Classe, Matiere, temps.GetUtcNow()));
        return Result.Success();
    }
}
