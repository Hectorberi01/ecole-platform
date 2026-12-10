using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

/// <summary>Année scolaire d'une école (ex. 2026-2027), découpée en trimestres ou semestres.</summary>
public sealed class AnneeScolaire : AggregateRoot<AnneeScolaireId>, ITenantOwned
{
    public const int DureeMaximaleEnJours = 366;

    private readonly List<Periode> _periodes = [];

    private AnneeScolaire(AnneeScolaireId id, Guid tenantId, DateOnly debut, DateOnly fin)
        : base(id)
    {
        TenantId = tenantId;
        Debut = debut;
        Fin = fin;
        Statut = StatutAnnee.EnPreparation;
    }

    public Guid TenantId { get; private set; }

    public DateOnly Debut { get; private set; }

    public DateOnly Fin { get; private set; }

    public StatutAnnee Statut { get; private set; }

    public DateTimeOffset? OuverteLe { get; private set; }

    public DateTimeOffset? ClotureeLe { get; private set; }

    public IReadOnlyCollection<Periode> Periodes => _periodes.AsReadOnly();

    public LibelleAnnee Libelle => LibelleAnnee.Commencant(Debut.Year);

    public bool EstOuverte => Statut == StatutAnnee.Ouverte;

    public static Result<AnneeScolaire> Creer(EcoleId ecole, DateOnly debut, DateOnly fin)
    {
        if (fin <= debut)
        {
            return AnneeScolaireErrors.PeriodeInvalide;
        }

        if (fin.Year != debut.Year + 1)
        {
            return AnneeScolaireErrors.AnneesCivilesNonConsecutives;
        }

        if (fin.DayNumber - debut.DayNumber > DureeMaximaleEnJours)
        {
            return AnneeScolaireErrors.DureeTropLongue;
        }

        return new AnneeScolaire(AnneeScolaireId.Nouveau(), ecole.Value, debut, fin);
    }

    public bool Contient(DateOnly date) => date >= Debut && date <= Fin;

    public Periode? PeriodeAu(DateOnly date) => _periodes.FirstOrDefault(p => p.Contient(date));

    /// <summary>Remplace le découpage tant que l'année est en préparation : périodes dans l'année, dans l'ordre, sans chevauchement.</summary>
    public Result DecouperEnPeriodes(TypePeriode type, IReadOnlyList<PlagePeriode> plages)
    {
        ArgumentNullException.ThrowIfNull(plages);
        if (Statut != StatutAnnee.EnPreparation)
        {
            return Result.Failure(AnneeScolaireErrors.PeriodesFigees);
        }

        if (plages.Count != type.NombreDePeriodes())
        {
            return Result.Failure(AnneeScolaireErrors.NombreDePeriodesInvalide);
        }

        if (plages.Any(p => p.Fin <= p.Debut || !Contient(p.Debut) || !Contient(p.Fin)))
        {
            return Result.Failure(AnneeScolaireErrors.PeriodeHorsAnnee);
        }

        if (plages.Zip(plages.Skip(1)).Any(paire => paire.Second.Debut <= paire.First.Fin))
        {
            return Result.Failure(AnneeScolaireErrors.PeriodesChevauchantes);
        }

        _periodes.Clear();
        _periodes.AddRange(plages.Select((plage, index) => Periode.Creer(type, index + 1, plage)));
        return Result.Success();
    }

    /// <summary>Une seule année ouverte par école : passer par OuvertureAnneeScolaire.</summary>
    public Result Ouvrir(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutAnnee.EnPreparation)
        {
            return Result.Failure(AnneeScolaireErrors.TransitionInterdite(Statut, StatutAnnee.Ouverte));
        }

        if (_periodes.Count == 0)
        {
            return Result.Failure(AnneeScolaireErrors.PeriodesNonDefinies);
        }

        var maintenant = temps.GetUtcNow();
        Statut = StatutAnnee.Ouverte;
        OuverteLe = maintenant;
        Raise(new AnneeScolaireOuverte(Id, TenantId, Libelle.Valeur, Debut, Fin, _periodes.OrderBy(p => p.Numero).Select(p => p.Debut).ToList(), maintenant));
        return Result.Success();
    }

    public Result Cloturer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutAnnee.Ouverte)
        {
            return Result.Failure(AnneeScolaireErrors.TransitionInterdite(Statut, StatutAnnee.Cloturee));
        }

        var maintenant = temps.GetUtcNow();
        if (DateOnly.FromDateTime(maintenant.UtcDateTime) < Fin)
        {
            return Result.Failure(AnneeScolaireErrors.ClotureAvantLaFin);
        }

        Statut = StatutAnnee.Cloturee;
        ClotureeLe = maintenant;
        Raise(new AnneeScolaireCloturee(Id, TenantId, maintenant));
        return Result.Success();
    }
}
