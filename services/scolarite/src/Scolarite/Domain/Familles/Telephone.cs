using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Familles;

/// <summary>Numéro au format international E.164. Un numéro béninois local est complété en +229.</summary>
public sealed class Telephone : ValueObject
{
    private Telephone(string numero) => Numero = numero;

    public string Numero { get; }

    public static Result<Telephone> Depuis(string saisie)
    {
        var brut = new string((saisie ?? string.Empty).Where(c => c is not (' ' or '.' or '-' or '(' or ')')).ToArray());
        if (brut.StartsWith("00", StringComparison.Ordinal))
        {
            brut = "+" + brut[2..];
        }

        var numero = brut switch
        {
            ['+', .. var chiffres] when chiffres.Length is >= 8 and <= 15 && chiffres.All(char.IsAsciiDigit) => brut,
            { Length: 10 } when brut.StartsWith("01", StringComparison.Ordinal) && brut.All(char.IsAsciiDigit) => "+229" + brut,
            { Length: 8 } when brut.All(char.IsAsciiDigit) => "+22901" + brut,
            _ => null,
        };

        return numero is null ? TuteurErrors.TelephoneInvalide : new Telephone(numero);
    }

    public override string ToString() => Numero;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Numero;
    }
}
