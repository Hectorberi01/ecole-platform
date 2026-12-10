using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Eleves;

/// <summary>Clé de la photo dans le stockage de fichiers (MinIO) : le domaine ne manipule jamais l'image.</summary>
public sealed class PhotoRef : ValueObject
{
    public const int LongueurMaximale = 300;

    private PhotoRef(string cle) => Cle = cle;

    public string Cle { get; }

    public static Result<PhotoRef> Depuis(string cle) => EstCleValide(cle) ? new PhotoRef(cle.Trim()) : EleveErrors.ReferenceFichierInvalide;

    internal static bool EstCleValide(string? cle) =>
        !string.IsNullOrWhiteSpace(cle) && cle.Trim().Length <= LongueurMaximale && !cle.Any(char.IsWhiteSpace) && !cle.Contains("..", StringComparison.Ordinal);

    public override string ToString() => Cle;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Cle;
    }
}
