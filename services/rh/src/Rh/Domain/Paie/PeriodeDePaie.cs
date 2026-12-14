using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Domain.Personnel;

namespace Rh.Domain.Paie;

/// <summary>Paie d'un mois pour toute l'école (RH-04) : bulletins modifiables en brouillon, figés une fois validés.</summary>
public sealed class PeriodeDePaie : AggregateRoot<PeriodeDePaieId>, ITenantOwned
{
    private readonly List<BulletinDePaie> _bulletins = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PeriodeDePaie()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private PeriodeDePaie(PeriodeDePaieId id, Guid tenantId, MoisPaie mois, PlafondAvance plafond)
        : base(id)
    {
        TenantId = tenantId;
        Mois = mois;
        Plafond = plafond;
        Statut = StatutPaie.Brouillon;
    }

    public Guid TenantId { get; private set; }

    public MoisPaie Mois { get; private set; }

    public PlafondAvance Plafond { get; private set; }

    public StatutPaie Statut { get; private set; }

    public IReadOnlyCollection<BulletinDePaie> Bulletins => _bulletins.AsReadOnly();

    /// <summary>Total des bruts : indicateur du fondateur (RE-01).</summary>
    public Money MasseSalariale => _bulletins.Aggregate(Money.Zero(), (total, b) => total + b.Brut);

    public static PeriodeDePaie Ouvrir(EcoleId ecole, MoisPaie mois, PlafondAvance plafond)
    {
        ArgumentNullException.ThrowIfNull(mois);
        ArgumentNullException.ThrowIfNull(plafond);
        return new PeriodeDePaie(PeriodeDePaieId.Nouveau(), ecole.Value, mois, plafond);
    }

    /// <summary>salaireBase : calculé par CalculateurPaie à partir du contrat (et des heures pour un vacataire).</summary>
    public Result AjouterBulletin(EmployeId employe, Money salaireBase)
    {
        var verification = VerifierModifiable();
        if (verification.IsFailure)
        {
            return verification;
        }

        if (salaireBase.Amount < 0 || salaireBase.Currency != Money.Xof)
        {
            return Result.Failure(PaieErrors.MontantInvalide);
        }

        if (_bulletins.Any(b => b.Employe == employe))
        {
            return Result.Failure(PaieErrors.BulletinEnDouble);
        }

        _bulletins.Add(BulletinDePaie.Creer(employe, salaireBase));
        return Result.Success();
    }

    public Result AjouterPrime(EmployeId employe, string libelle, Money montant) =>
        Modifier(employe, libelle, montant, (bulletin, l, m) => bulletin.AjouterPrime(l, m));

    public Result AjouterRetenue(EmployeId employe, string libelle, Money montant) =>
        Modifier(employe, libelle, montant, (bulletin, l, m) => bulletin.AjouterRetenue(l, m));

    /// <summary>Prime ou retenue retirée tant que la paie n'est pas validée.</summary>
    public Result RetirerElement(EmployeId employe, Guid element)
    {
        var verification = VerifierModifiable();
        if (verification.IsFailure)
        {
            return verification;
        }

        var bulletin = _bulletins.SingleOrDefault(b => b.Employe == employe);
        if (bulletin is null)
        {
            return Result.Failure(PaieErrors.BulletinIntrouvable);
        }

        return bulletin.RetirerElement(element) ? Result.Success() : Result.Failure(PaieErrors.ElementIntrouvable);
    }

    /// <summary>Le cumul des avances du mois ne dépasse pas le plafond (par défaut la moitié du salaire de base).</summary>
    public Result AccorderAvance(EmployeId employe, Money montant, DateOnly versee)
    {
        var bulletin = _bulletins.SingleOrDefault(b => b.Employe == employe);
        if (bulletin is not null && (bulletin.TotalAvances + montant).Amount > Plafond.Pour(bulletin.SalaireBase).Amount)
        {
            return Result.Failure(PaieErrors.PlafondAvanceDepasse);
        }

        return Modifier(employe, "Avance", montant, (b, _, m) => b.AjouterAvance(m, versee));
    }

    public Result Valider(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutPaie.Brouillon)
        {
            return Result.Failure(PaieErrors.TransitionInterdite(Statut, StatutPaie.Validee));
        }

        if (_bulletins.Count == 0)
        {
            return Result.Failure(PaieErrors.AucunBulletin);
        }

        if (_bulletins.Any(b => b.Net.Amount < 0))
        {
            return Result.Failure(PaieErrors.NetNegatif);
        }

        Statut = StatutPaie.Validee;
        Raise(new PaieValidee(Id, Mois, MasseSalariale, _bulletins.Count, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result MarquerPayee(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutPaie.Validee)
        {
            return Result.Failure(PaieErrors.TransitionInterdite(Statut, StatutPaie.Payee));
        }

        Statut = StatutPaie.Payee;
        Raise(new PaiePayee(Id, Mois, temps.GetUtcNow()));
        return Result.Success();
    }

    private Result VerifierModifiable() => Statut == StatutPaie.Brouillon ? Result.Success() : Result.Failure(PaieErrors.PaieFigee);

    private Result Modifier(EmployeId employe, string libelle, Money montant, Action<BulletinDePaie, string, Money> modification)
    {
        var verification = VerifierModifiable();
        if (verification.IsFailure)
        {
            return verification;
        }

        var bulletin = _bulletins.SingleOrDefault(b => b.Employe == employe);
        if (bulletin is null)
        {
            return Result.Failure(PaieErrors.BulletinIntrouvable);
        }

        if (string.IsNullOrWhiteSpace(libelle) || montant.Amount <= 0 || montant.Currency != Money.Xof)
        {
            return Result.Failure(PaieErrors.MontantInvalide);
        }

        modification(bulletin, libelle, montant);
        return Result.Success();
    }
}
