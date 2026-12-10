using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Discipline;

/// <summary>Heures de retenue ou jours d'exclusion temporaire, de 1 à 15.</summary>
public sealed class DureeSanction : ValueObject
{
    private DureeSanction(int valeur) => Valeur = valeur;

    public int Valeur { get; }

    public static Result<DureeSanction> Depuis(int valeur) => valeur is >= 1 and <= 15 ? new DureeSanction(valeur) : DisciplineErrors.DureeInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
