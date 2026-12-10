using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Présences d'une classe sur un mois, cumulées depuis AppelValide et AbsenceJustifiee : base du taux d'absentéisme.</summary>
public sealed class PresencesClasseMois : ITenantOwned
{
    private PresencesClasseMois(Guid tenantId, Guid classe, int annee, int mois)
    {
        TenantId = tenantId;
        Classe = classe;
        Annee = annee;
        Mois = mois;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public int Annee { get; private set; }

    public int Mois { get; private set; }

    public int Presents { get; private set; }

    public int Absents { get; private set; }

    public int Retards { get; private set; }

    /// <summary>Peut précéder l'appel correspondant (topics différents) : d'où le plancher à 0 ci-dessous.</summary>
    public int Justifiees { get; private set; }

    public int AbsencesNonJustifiees => Math.Max(0, Absents - Justifiees);

    public int Appels => Presents + Absents + Retards;

    /// <summary>Absences non justifiées sur élèves appelés, en pourcentage à une décimale ; 0 sans appel.</summary>
    public decimal TauxAbsenteisme => Appels == 0 ? 0m : decimal.Round(AbsencesNonJustifiees * 100m / Appels, 1, MidpointRounding.AwayFromZero);

    public static PresencesClasseMois Ouvrir(EcoleId ecole, Guid classe, int annee, int mois) => new(ecole.Value, classe, annee, mois);

    public void EnregistrerAppel(int presents, int absents, int retards)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(presents);
        ArgumentOutOfRangeException.ThrowIfNegative(absents);
        ArgumentOutOfRangeException.ThrowIfNegative(retards);
        Presents += presents;
        Absents += absents;
        Retards += retards;
    }

    public void JustifierAbsence() => Justifiees++;
}
