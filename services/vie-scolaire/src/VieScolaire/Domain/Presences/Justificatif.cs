using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Presences;

/// <summary>Motif donné par le parent et, si fourni, clé du document (certificat médical...). Le motif médical ne quitte jamais le service.</summary>
public sealed class Justificatif : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Justificatif()
    {
    }
#pragma warning restore CS8618

    private Justificatif(string motif, string? piece)
    {
        Motif = motif;
        Piece = piece;
    }

    public string Motif { get; }

    public string? Piece { get; }

    public static Result<Justificatif> Depuis(string motif, string? piece = null)
    {
        var texte = (motif ?? string.Empty).Trim();
        var pieceValide = piece is null || (!string.IsNullOrWhiteSpace(piece) && !piece.Any(char.IsWhiteSpace) && !piece.Contains("..", StringComparison.Ordinal));
        return texte.Length is >= 3 and <= 300 && pieceValide ? new Justificatif(texte, piece) : PresencesErrors.JustificatifInvalide;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Motif;
        yield return Piece;
    }
}
