using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Domain.Presences;

/// <summary>Absence d'un élève à une séance (VS-02) ; AbsenceSignalee prévient le parent le jour même (VS-03).</summary>
public sealed class Absence : AggregateRoot<AbsenceId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Absence()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Absence(AbsenceId id, Guid tenantId, Guid eleve, Guid classe, SeanceId seance, DateOnly date)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Classe = classe;
        Seance = seance;
        Date = date;
        Statut = StatutAbsence.NonJustifiee;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public Guid Classe { get; private set; }

    public SeanceId Seance { get; private set; }

    public DateOnly Date { get; private set; }

    public StatutAbsence Statut { get; private set; }

    public Justificatif? Justificatif { get; private set; }

    public string? MotifRefus { get; private set; }

    /// <summary>Une absence par élève absent d'un appel validé.</summary>
    public static IReadOnlyCollection<Absence> DepuisAppel(Seance seance, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(seance);
        ArgumentNullException.ThrowIfNull(temps);
        if (seance.Appel?.EstValide != true)
        {
            return [];
        }

        var maintenant = temps.GetUtcNow();
        return seance.Appel.Absents.Select(eleve =>
        {
            var absence = new Absence(AbsenceId.Nouveau(), seance.TenantId, eleve, seance.Classe, seance.Id, seance.Date);
            absence.Raise(new AbsenceSignalee(absence.Id, eleve, seance.Classe, seance.Id, seance.Date, maintenant));
            return absence;
        }).ToList();
    }

    public Result Justifier(Justificatif justificatif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(justificatif);
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutAbsence.Justifiee)
        {
            return Result.Failure(PresencesErrors.DejaJustifiee);
        }

        Statut = StatutAbsence.Justifiee;
        Justificatif = justificatif;
        Raise(new AbsenceJustifiee(Id, Eleve, Classe, Date, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>L'élève absent à l'appel est arrivé en retard (surveillant) : l'absence n'a plus lieu d'être.</summary>
    public Result ConvertirEnRetard(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut is StatutAbsence.Justifiee or StatutAbsence.ConvertieEnRetard)
        {
            return Result.Failure(PresencesErrors.DejaJustifiee);
        }

        Statut = StatutAbsence.ConvertieEnRetard;
        Raise(new AbsenceConvertieEnRetard(Id, Eleve, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Le parent dépose un justificatif (de nouveau après un refus) ; la vie scolaire l'accepte ou le refuse.</summary>
    public Result DeposerJustificatif(Justificatif justificatif)
    {
        ArgumentNullException.ThrowIfNull(justificatif);
        if (Statut is not (StatutAbsence.NonJustifiee or StatutAbsence.JustificatifRefuse))
        {
            return Result.Failure(PresencesErrors.JustificatifNonAttendu);
        }

        Statut = StatutAbsence.JustificatifDepose;
        Justificatif = justificatif;
        MotifRefus = null;
        return Result.Success();
    }

    public Result AccepterJustificatif(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutAbsence.JustificatifDepose)
        {
            return Result.Failure(PresencesErrors.AucunJustificatifDepose);
        }

        Statut = StatutAbsence.Justifiee;
        Raise(new AbsenceJustifiee(Id, Eleve, Classe, Date, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Motif visible du parent, qui peut déposer un autre justificatif.</summary>
    public Result RefuserJustificatif(string motif)
    {
        if (Statut != StatutAbsence.JustificatifDepose)
        {
            return Result.Failure(PresencesErrors.AucunJustificatifDepose);
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(PresencesErrors.MotifRefusObligatoire);
        }

        Statut = StatutAbsence.JustificatifRefuse;
        MotifRefus = motif.Trim();
        return Result.Success();
    }
}
