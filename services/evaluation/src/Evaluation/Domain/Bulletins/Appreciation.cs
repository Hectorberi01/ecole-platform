using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Bulletins;

/// <summary>Commentaire d'un enseignant ou du conseil (« Bon trimestre, continuez »).</summary>
public sealed class Appreciation : ValueObject
{
    private Appreciation(string texte) => Texte = texte;

    public string Texte { get; }

    public static Result<Appreciation> Depuis(string texte)
    {
        var appreciation = (texte ?? string.Empty).Trim();
        return appreciation.Length is >= 1 and <= 300 ? new Appreciation(appreciation) : BulletinsErrors.AppreciationInvalide;
    }

    public override string ToString() => Texte;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Texte;
    }
}
