using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Annonces;

public sealed class CreneauRendezVous : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private CreneauRendezVous()
    {
    }
#pragma warning restore CS8618

    private CreneauRendezVous(DateTimeOffset debut, TimeSpan duree)
    {
        Debut = debut;
        Duree = duree;
    }

    public DateTimeOffset Debut { get; }

    public TimeSpan Duree { get; }

    public DateTimeOffset Fin => Debut + Duree;

    public static Result<CreneauRendezVous> Depuis(DateTimeOffset debut, TimeSpan duree) =>
        duree >= TimeSpan.FromMinutes(10) && duree <= TimeSpan.FromMinutes(120) ? new CreneauRendezVous(debut, duree) : AnnoncesErrors.CreneauInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Debut;
        yield return Duree;
    }
}
