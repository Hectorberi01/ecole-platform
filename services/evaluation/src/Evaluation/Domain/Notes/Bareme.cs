using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Notes;

/// <summary>Note maximale d'une évaluation (une interrogation peut être sur 10).</summary>
public sealed class Bareme : ValueObject
{
    private Bareme(int maximum) => Maximum = maximum;

    public static Bareme Sur20 { get; } = new(20);

    public int Maximum { get; }

    public static Result<Bareme> Depuis(int maximum) => maximum is >= 5 and <= 100 ? new Bareme(maximum) : NotesErrors.BaremeInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Maximum;
    }
}
