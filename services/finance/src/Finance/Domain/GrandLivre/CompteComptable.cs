using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.GrandLivre;

/// <summary>Compte du plan SYSCOHADA (ex. 571 caisse, 411 clients, 706 prestations).</summary>
public sealed class CompteComptable : ValueObject
{
    private CompteComptable(string numero) => Numero = numero;

    public string Numero { get; }

    public int Classe => Numero[0] - '0';

    public static Result<CompteComptable> Depuis(string numero)
    {
        var valeur = (numero ?? string.Empty).Trim();
        return valeur.Length is >= 2 and <= 10 && valeur.All(char.IsAsciiDigit) && valeur[0] != '0'
            ? new CompteComptable(valeur)
            : GrandLivreErrors.CompteInvalide;
    }

    public override string ToString() => Numero;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Numero;
    }
}
