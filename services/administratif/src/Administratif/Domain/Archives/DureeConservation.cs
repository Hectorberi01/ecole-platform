using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Archives;

/// <summary>Durée légale de conservation d'un dossier, en années après le dernier élément.</summary>
public sealed class DureeConservation : ValueObject
{
    private DureeConservation(int annees) => Annees = annees;

    /// <summary>Dossier scolaire : conservé 50 ans (hypothèse à valider avec un juriste).</summary>
    public static DureeConservation DossierScolaire { get; } = new(50);

    public int Annees { get; }

    public static Result<DureeConservation> Depuis(int annees) => annees is >= 1 and <= 100 ? new DureeConservation(annees) : ArchivesErrors.DureeInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Annees;
    }
}
