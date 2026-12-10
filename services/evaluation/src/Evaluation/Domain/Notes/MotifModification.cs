using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Notes;

public sealed class MotifModification : ValueObject
{
    private MotifModification(string texte) => Texte = texte;

    public string Texte { get; }

    public static Result<MotifModification> Depuis(string texte)
    {
        var motif = (texte ?? string.Empty).Trim();
        return motif.Length is >= 10 and <= 300 ? new MotifModification(motif) : NotesErrors.MotifInvalide;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Texte;
    }
}
