using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Domain.Personnel;

namespace Rh.Domain.Temps;

/// <summary>Absence autorisée d'un employé ; deux congés accordés ne se chevauchent pas.</summary>
public sealed class Conge : AggregateRoot<CongeId>, ITenantOwned
{
    private Conge(CongeId id, Guid tenantId, EmployeId employe, TypeConge type, DateOnly debut, DateOnly fin)
        : base(id)
    {
        TenantId = tenantId;
        Employe = employe;
        Type = type;
        Debut = debut;
        Fin = fin;
        Statut = StatutConge.Demande;
    }

    public Guid TenantId { get; private set; }

    public EmployeId Employe { get; private set; }

    public TypeConge Type { get; private set; }

    public DateOnly Debut { get; private set; }

    public DateOnly Fin { get; private set; }

    public StatutConge Statut { get; private set; }

    public int NombreDeJours => Fin.DayNumber - Debut.DayNumber + 1;

    public static Result<Conge> Demander(EcoleId ecole, EmployeId employe, TypeConge type, DateOnly debut, DateOnly fin) =>
        fin < debut ? TempsErrors.PeriodeInvalide : new Conge(CongeId.Nouveau(), ecole.Value, employe, type, debut, fin);

    /// <summary>congesAccordes : congés déjà accordés au même employé.</summary>
    public Result Accorder(IReadOnlyCollection<Conge> congesAccordes, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(congesAccordes);
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutConge.Demande)
        {
            return Result.Failure(TempsErrors.CongeTransitionInterdite(Statut, StatutConge.Accorde));
        }

        if (congesAccordes.Any(c => c.Id != Id && c.Employe == Employe && c.Statut == StatutConge.Accorde && c.Debut <= Fin && Debut <= c.Fin))
        {
            return Result.Failure(TempsErrors.Chevauchement);
        }

        Statut = StatutConge.Accorde;
        Raise(new CongeAccorde(Id, Employe, Type, Debut, Fin, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Refuser() => Passer(StatutConge.Demande, StatutConge.Refuse);

    /// <summary>Annulation possible avant le premier jour.</summary>
    public Result Annuler(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime) >= Debut || Statut is not (StatutConge.Demande or StatutConge.Accorde))
        {
            return Result.Failure(TempsErrors.CongeTransitionInterdite(Statut, StatutConge.Annule));
        }

        Statut = StatutConge.Annule;
        return Result.Success();
    }

    private Result Passer(StatutConge attendu, StatutConge suivant)
    {
        if (Statut != attendu)
        {
            return Result.Failure(TempsErrors.CongeTransitionInterdite(Statut, suivant));
        }

        Statut = suivant;
        return Result.Success();
    }
}
