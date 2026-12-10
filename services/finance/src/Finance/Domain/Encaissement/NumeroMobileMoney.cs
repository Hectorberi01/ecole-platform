using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Encaissement;

/// <summary>Numéro béninois du compte Mobile Money payeur, au format +22901XXXXXXXX.</summary>
public sealed class NumeroMobileMoney : ValueObject
{
    private NumeroMobileMoney(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<NumeroMobileMoney> Depuis(string saisie)
    {
        var chiffres = new string((saisie ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
        if (chiffres.StartsWith("00229", StringComparison.Ordinal))
        {
            chiffres = chiffres[2..];
        }

        var local = chiffres switch
        {
            { Length: 13 } when chiffres.StartsWith("22901", StringComparison.Ordinal) => chiffres[3..],
            { Length: 10 } when chiffres.StartsWith("01", StringComparison.Ordinal) => chiffres,
            { Length: 8 } => "01" + chiffres,
            _ => null,
        };
        return local is null ? EncaissementErrors.NumeroMobileMoneyInvalide : new NumeroMobileMoney("+229" + local);
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
