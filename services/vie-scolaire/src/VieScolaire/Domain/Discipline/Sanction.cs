using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Discipline;

/// <summary>Sanction prononcée contre un élève, liée ou non à un incident. Jamais transférée à une autre école.</summary>
public sealed class Sanction : AggregateRoot<SanctionId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Sanction()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Sanction(
        SanctionId id, Guid tenantId, Guid eleve, IncidentId? incident, TypeSanction type, DureeSanction? duree, DateOnly debut, Guid prononceePar, StatutSanction statut)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Incident = incident;
        Type = type;
        Duree = duree;
        Debut = debut;
        PrononceePar = prononceePar;
        Statut = statut;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public IncidentId? Incident { get; private set; }

    public TypeSanction Type { get; private set; }

    public DureeSanction? Duree { get; private set; }

    public DateOnly Debut { get; private set; }

    public Guid PrononceePar { get; private set; }

    public StatutSanction Statut { get; private set; }

    public string? MotifAnnulation { get; private set; }

    /// <summary>Par la direction : prononcée d'emblée. Une exclusion exige un incident de gravité 3 ou 4 impliquant l'élève.</summary>
    public static Result<Sanction> Prononcer(
        EcoleId ecole, Guid eleve, Incident? incident, TypeSanction type, DureeSanction? duree, DateOnly debut, Guid prononceePar, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var sanction = Creer(ecole, eleve, incident, type, duree, debut, prononceePar, StatutSanction.Prononcee);
        if (sanction.IsSuccess)
        {
            sanction.Value.Raise(new SanctionPrononcee(sanction.Value.Id, eleve, type, debut, temps.GetUtcNow()));
        }

        return sanction;
    }

    /// <summary>Par le surveillant ou un enseignant : la direction valide ou annule. Mêmes règles que Prononcer.</summary>
    public static Result<Sanction> Proposer(
        EcoleId ecole, Guid eleve, Incident? incident, TypeSanction type, DureeSanction? duree, DateOnly debut, Guid proposeePar) =>
        Creer(ecole, eleve, incident, type, duree, debut, proposeePar, StatutSanction.Proposee);

    /// <summary>La direction valide la proposition : la sanction est prononcée (parents prévenus).</summary>
    public Result Valider(Guid validePar, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutSanction.Proposee)
        {
            return Result.Failure(DisciplineErrors.TransitionInterdite(Statut, StatutSanction.Prononcee));
        }

        Statut = StatutSanction.Prononcee;
        PrononceePar = validePar;
        Raise(new SanctionPrononcee(Id, Eleve, Type, Debut, temps.GetUtcNow()));
        return Result.Success();
    }

    private static Result<Sanction> Creer(
        EcoleId ecole, Guid eleve, Incident? incident, TypeSanction type, DureeSanction? duree, DateOnly debut, Guid auteur, StatutSanction statut)
    {
        var avecDuree = type is TypeSanction.Retenue or TypeSanction.ExclusionTemporaire;
        if (avecDuree != (duree is not null))
        {
            return DisciplineErrors.DureeIncoherente;
        }

        if (incident is not null && !incident.Eleves.Contains(eleve))
        {
            return DisciplineErrors.EleveNonImplique;
        }

        var exclusion = type is TypeSanction.ExclusionTemporaire or TypeSanction.ExclusionDefinitive;
        if (exclusion && (incident is null || !incident.Gravite.PermetLExclusion))
        {
            return DisciplineErrors.ExclusionSansIncidentGrave;
        }

        return new Sanction(SanctionId.Nouveau(), ecole.Value, eleve, incident?.Id, type, duree, debut, auteur, statut);
    }

    public Result Executer()
    {
        if (Statut != StatutSanction.Prononcee)
        {
            return Result.Failure(DisciplineErrors.TransitionInterdite(Statut, StatutSanction.Executee));
        }

        Statut = StatutSanction.Executee;
        return Result.Success();
    }

    /// <summary>Une proposition refusée par la direction est aussi annulée.</summary>
    public Result Annuler(string motif)
    {
        if (Statut is not (StatutSanction.Proposee or StatutSanction.Prononcee))
        {
            return Result.Failure(DisciplineErrors.TransitionInterdite(Statut, StatutSanction.Annulee));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(DisciplineErrors.MotifObligatoire);
        }

        Statut = StatutSanction.Annulee;
        MotifAnnulation = motif.Trim();
        return Result.Success();
    }
}
