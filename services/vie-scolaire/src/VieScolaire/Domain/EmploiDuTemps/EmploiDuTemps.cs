using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Semaine type d'une classe pour une année ; publiée seulement sans conflit d'enseignant ou de salle.</summary>
public sealed class EmploiDuTemps : AggregateRoot<EmploiDuTempsId>, ITenantOwned
{
    private readonly List<Creneau> _creneaux = [];

    private EmploiDuTemps(EmploiDuTempsId id, Guid tenantId, Guid classe, Guid anneeScolaire)
        : base(id)
    {
        TenantId = tenantId;
        Classe = classe;
        AnneeScolaire = anneeScolaire;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    public DateTimeOffset? PublieLe { get; private set; }

    public IReadOnlyCollection<Creneau> Creneaux => _creneaux.AsReadOnly();

    public static EmploiDuTemps Creer(EcoleId ecole, Guid classe, Guid anneeScolaire) => new(EmploiDuTempsId.Nouveau(), ecole.Value, classe, anneeScolaire);

    /// <summary>Modifier un emploi du temps publié le repasse en brouillon : il faut le republier.</summary>
    public Result<CreneauId> AjouterCreneau(JourSemaine jour, CreneauHoraire horaire, string matiere, Guid enseignant, Salle? salle)
    {
        ArgumentNullException.ThrowIfNull(horaire);
        if (string.IsNullOrWhiteSpace(matiere))
        {
            return EmploiDuTempsErrors.MatiereObligatoire;
        }

        if (_creneaux.Any(c => c.Chevauche(jour, horaire)))
        {
            return EmploiDuTempsErrors.ChevauchementDansLaClasse;
        }

        var creneau = Creneau.Creer(jour, horaire, matiere, enseignant, salle);
        _creneaux.Add(creneau);
        PublieLe = null;
        return creneau.Id;
    }

    public Result RetirerCreneau(CreneauId creneau)
    {
        if (_creneaux.RemoveAll(c => c.Id == creneau) == 0)
        {
            return Result.Failure(EmploiDuTempsErrors.CreneauIntrouvable);
        }

        PublieLe = null;
        return Result.Success();
    }

    /// <summary>autres : emplois du temps des autres classes de l'école pour la même année.</summary>
    public Result Publier(IEnumerable<EmploiDuTemps> autres, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(autres);
        ArgumentNullException.ThrowIfNull(temps);
        if (_creneaux.Count == 0)
        {
            return Result.Failure(EmploiDuTempsErrors.Vide);
        }

        if (DetecteurConflits.Detecter(this, autres).Count > 0)
        {
            return Result.Failure(EmploiDuTempsErrors.ConflitsAResoudre);
        }

        PublieLe = temps.GetUtcNow();
        Raise(new EmploiDuTempsPublie(Id, Classe, _creneaux.Count, PublieLe.Value));
        return Result.Success();
    }
}
