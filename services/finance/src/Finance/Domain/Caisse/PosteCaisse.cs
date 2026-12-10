using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Caisse;

/// <summary>Guichet de l'école (C1, C2...) ; MM pour les paiements Mobile Money. Hors ligne, chaque poste numérote ses reçus.</summary>
public sealed class PosteCaisse : ValueObject
{
    private PosteCaisse(string code) => Code = code;

    public static PosteCaisse MobileMoney { get; } = new("MM");

    public string Code { get; }

    public static Result<PosteCaisse> Depuis(string code)
    {
        var valeur = (code ?? string.Empty).Trim().ToUpperInvariant();
        return valeur.Length is >= 1 and <= 6 && valeur.All(char.IsAsciiLetterOrDigit) && valeur != MobileMoney.Code
            ? new PosteCaisse(valeur)
            : CaisseErrors.PosteInvalide;
    }

    public override string ToString() => Code;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }
}
