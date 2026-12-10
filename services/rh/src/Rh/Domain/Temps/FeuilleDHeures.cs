using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;

namespace Rh.Domain.Temps;

/// <summary>Heures d'un vacataire pour un mois (RH-03), alimentées par les séances effectuées ; validée, elle sert à la paie.</summary>
public sealed class FeuilleDHeures : AggregateRoot<FeuilleDHeuresId>, ITenantOwned
{
    private readonly List<LigneHeures> _lignes = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private FeuilleDHeures()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private FeuilleDHeures(FeuilleDHeuresId id, Guid tenantId, EmployeId employe, MoisPaie mois)
        : base(id)
    {
        TenantId = tenantId;
        Employe = employe;
        Mois = mois;
        Statut = StatutFeuille.Brouillon;
    }

    public Guid TenantId { get; private set; }

    public EmployeId Employe { get; private set; }

    public MoisPaie Mois { get; private set; }

    public StatutFeuille Statut { get; private set; }

    public string? MotifRejet { get; private set; }

    public IReadOnlyCollection<LigneHeures> Lignes => _lignes.AsReadOnly();

    public int TotalMinutes => _lignes.Sum(l => l.Duree.Minutes);

    public static FeuilleDHeures Ouvrir(EcoleId ecole, EmployeId employe, MoisPaie mois)
    {
        ArgumentNullException.ThrowIfNull(mois);
        return new FeuilleDHeures(FeuilleDHeuresId.Nouveau(), ecole.Value, employe, mois);
    }

    public Result AjouterSeance(Guid seance, DateOnly date, Guid classe, HeuresEffectuees duree)
    {
        ArgumentNullException.ThrowIfNull(duree);
        if (Statut != StatutFeuille.Brouillon)
        {
            return Result.Failure(TempsErrors.FeuilleTransitionInterdite(Statut, StatutFeuille.Brouillon));
        }

        if (!Mois.Contient(date))
        {
            return Result.Failure(TempsErrors.HorsDuMois);
        }

        if (_lignes.Any(l => l.Seance == seance))
        {
            return Result.Failure(TempsErrors.SeanceDejaComptee);
        }

        _lignes.Add(LigneHeures.Creer(seance, date, classe, duree));
        return Result.Success();
    }

    public Result Soumettre()
    {
        if (Statut != StatutFeuille.Brouillon)
        {
            return Result.Failure(TempsErrors.FeuilleTransitionInterdite(Statut, StatutFeuille.Soumise));
        }

        if (_lignes.Count == 0)
        {
            return Result.Failure(TempsErrors.FeuilleVide);
        }

        Statut = StatutFeuille.Soumise;
        MotifRejet = null;
        return Result.Success();
    }

    public Result Valider(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutFeuille.Soumise)
        {
            return Result.Failure(TempsErrors.FeuilleTransitionInterdite(Statut, StatutFeuille.Validee));
        }

        Statut = StatutFeuille.Validee;
        Raise(new FeuilleDHeuresValidee(Id, Employe, Mois, TotalMinutes, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Le censeur renvoie la feuille au vacataire avec un motif.</summary>
    public Result Rejeter(string motif)
    {
        if (Statut != StatutFeuille.Soumise)
        {
            return Result.Failure(TempsErrors.FeuilleTransitionInterdite(Statut, StatutFeuille.Brouillon));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(TempsErrors.MotifObligatoire);
        }

        Statut = StatutFeuille.Brouillon;
        MotifRejet = motif.Trim();
        return Result.Success();
    }
}
