using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.CahierDeTextes;

/// <summary>Jour où le devoir est à rendre, après la séance où il est donné.</summary>
public sealed class DateRemise : ValueObject
{
    private DateRemise(DateOnly valeur) => Valeur = valeur;

    public DateOnly Valeur { get; }

    public static Result<DateRemise> Apres(DateOnly seance, DateOnly remise) => remise > seance ? new DateRemise(remise) : CahierDeTextesErrors.DateRemiseInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
