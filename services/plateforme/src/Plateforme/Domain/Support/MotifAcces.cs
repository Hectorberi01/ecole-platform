using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Support;

/// <summary>Raison pour laquelle un agent HBA entre dans les données d'une école ; tracée et visible de l'école.</summary>
public sealed class MotifAcces : ValueObject
{
    public const int LongueurMaximale = 300;

    private MotifAcces(string texte) => Texte = texte;

    public string Texte { get; }

    public static Result<MotifAcces> Depuis(string texte)
    {
        var motif = (texte ?? string.Empty).Trim();
        return motif.Length is >= 10 and <= LongueurMaximale ? new MotifAcces(motif) : SupportErrors.MotifInvalide;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Texte;
    }
}
