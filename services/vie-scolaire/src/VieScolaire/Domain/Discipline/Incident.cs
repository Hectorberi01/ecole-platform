using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Discipline;

/// <summary>Fait signalé par un surveillant ou un enseignant. Jamais transféré à une autre école.</summary>
public sealed class Incident : AggregateRoot<IncidentId>, ITenantOwned
{
    private readonly List<Guid> _eleves;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Incident()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Incident(IncidentId id, Guid tenantId, DateOnly date, string description, Gravite gravite, List<Guid> eleves, Guid signalePar)
        : base(id)
    {
        TenantId = tenantId;
        Date = date;
        Description = description;
        Gravite = gravite;
        _eleves = eleves;
        SignalePar = signalePar;
    }

    public Guid TenantId { get; private set; }

    public DateOnly Date { get; private set; }

    public string Description { get; private set; }

    public Gravite Gravite { get; private set; }

    public IReadOnlyCollection<Guid> Eleves => _eleves.AsReadOnly();

    public Guid SignalePar { get; private set; }

    public static Result<Incident> Signaler(EcoleId ecole, DateOnly date, string description, Gravite gravite, IEnumerable<Guid> eleves, Guid signalePar, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(gravite);
        ArgumentNullException.ThrowIfNull(eleves);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length is < 5 or > 2000)
        {
            return DisciplineErrors.DescriptionObligatoire;
        }

        var impliques = eleves.Where(e => e != Guid.Empty).Distinct().ToList();
        if (impliques.Count == 0)
        {
            return DisciplineErrors.SansEleve;
        }

        var maintenant = temps.GetUtcNow();
        if (date > DateOnly.FromDateTime(maintenant.UtcDateTime))
        {
            return DisciplineErrors.DateFuture;
        }

        var incident = new Incident(IncidentId.Nouveau(), ecole.Value, date, description.Trim(), gravite, impliques, signalePar);
        incident.Raise(new IncidentSignale(incident.Id, gravite.Niveau, impliques.Count, date, maintenant));
        return incident;
    }
}
