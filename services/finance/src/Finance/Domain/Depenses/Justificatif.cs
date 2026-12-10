using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Depenses;

/// <summary>Clé de la pièce justificative (facture scannée) dans le stockage de fichiers.</summary>
public sealed class Justificatif : ValueObject
{
    private Justificatif(string cle) => Cle = cle;

    public string Cle { get; }

    public static Result<Justificatif> Depuis(string cle) =>
        !string.IsNullOrWhiteSpace(cle) && cle.Length <= 300 && !cle.Any(char.IsWhiteSpace) && !cle.Contains("..", StringComparison.Ordinal)
            ? new Justificatif(cle)
            : DepensesErrors.JustificatifInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Cle;
    }
}
