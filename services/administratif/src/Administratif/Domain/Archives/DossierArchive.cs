using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Archives;

/// <summary>Parcours complet d'un élève dans l'école (AD-03), en ajout seul : rien ne s'efface avant la fin de la durée de conservation.</summary>
public sealed class DossierArchive : AggregateRoot<DossierArchiveId>, ITenantOwned
{
    private readonly List<ElementArchive> _elements = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private DossierArchive()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private DossierArchive(DossierArchiveId id, Guid tenantId, Guid eleve, DureeConservation conservation)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Conservation = conservation;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public DureeConservation Conservation { get; private set; }

    public IReadOnlyCollection<ElementArchive> Elements => _elements.AsReadOnly();

    public static DossierArchive Ouvrir(EcoleId ecole, Guid eleve, DureeConservation conservation)
    {
        ArgumentNullException.ThrowIfNull(conservation);
        return new DossierArchive(DossierArchiveId.Nouveau(), ecole.Value, eleve, conservation);
    }

    /// <summary>Idempotent : une référence déjà archivée est ignorée (un événement rejoué n'ajoute rien).</summary>
    public Result Archiver(NatureElement nature, Guid reference, string libelle, DateOnly date, string? fichier, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (reference == Guid.Empty || string.IsNullOrWhiteSpace(libelle))
        {
            return Result.Failure(ArchivesErrors.ElementInvalide);
        }

        if (_elements.Any(e => e.Reference == reference && e.Nature == nature))
        {
            return Result.Success();
        }

        _elements.Add(ElementArchive.Creer(nature, reference, libelle, date, fichier));
        Raise(new DossierArchiveMisAJour(Id, Eleve, _elements.Count, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Date à partir de laquelle le dossier peut être purgé ; nulle tant qu'il est vide.</summary>
    public DateOnly? PurgeableLe => _elements.Count == 0 ? null : _elements.Max(e => e.Date).AddYears(Conservation.Annees);
}
