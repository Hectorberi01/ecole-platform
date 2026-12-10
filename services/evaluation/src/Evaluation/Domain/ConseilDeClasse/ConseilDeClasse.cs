using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.ConseilDeClasse;

/// <summary>Conseil de classe d'une période (EV-06) : décisions par élève, figées à la clôture.</summary>
public sealed class ConseilDeClasse : AggregateRoot<ConseilDeClasseId>, ITenantOwned
{
    private readonly List<DecisionEleve> _decisions = [];

    private ConseilDeClasse(ConseilDeClasseId id, Guid tenantId, Guid classe, Guid periode, DateOnly date, bool finDAnnee)
        : base(id)
    {
        TenantId = tenantId;
        Classe = classe;
        Periode = periode;
        Date = date;
        FinDAnnee = finDAnnee;
        Statut = StatutConseil.Planifie;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public Guid Periode { get; private set; }

    public DateOnly Date { get; private set; }

    /// <summary>Conseil de la dernière période : décide aussi du passage ou du redoublement.</summary>
    public bool FinDAnnee { get; private set; }

    public StatutConseil Statut { get; private set; }

    public IReadOnlyCollection<DecisionEleve> Decisions => _decisions.AsReadOnly();

    public static ConseilDeClasse Planifier(EcoleId ecole, Guid classe, Guid periode, DateOnly date, bool finDAnnee) =>
        new(ConseilDeClasseId.Nouveau(), ecole.Value, classe, periode, date, finDAnnee);

    public Result PrendreDecision(Guid eleve, TypeDecision type, string? commentaire, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutConseil.Cloture)
        {
            return Result.Failure(ConseilDeClasseErrors.Cloture);
        }

        var categorie = DecisionEleve.Categoriser(type);
        if (categorie == 3 && !FinDAnnee)
        {
            return Result.Failure(ConseilDeClasseErrors.OrientationEnCoursDAnnee);
        }

        if (_decisions.Any(d => d.Eleve == eleve && d.Categorie == categorie))
        {
            return Result.Failure(ConseilDeClasseErrors.DecisionEnDouble);
        }

        _decisions.Add(DecisionEleve.Creer(eleve, type, commentaire));
        Raise(new DecisionConseilPrise(Id, eleve, type, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Cloturer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutConseil.Cloture)
        {
            return Result.Failure(ConseilDeClasseErrors.Cloture);
        }

        Statut = StatutConseil.Cloture;
        Raise(new ConseilDeClasseCloture(Id, Classe, Periode, _decisions.Count, temps.GetUtcNow()));
        return Result.Success();
    }
}
