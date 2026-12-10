using System.Security.Cryptography;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Mobilite;

/// <summary>Identifiant de l'élève commun à toutes les écoles de la plateforme, lisible : EL-XXXX-XXXX.</summary>
public sealed class IdentifiantElevePlateforme : ValueObject
{
    // Alphabet de Crockford : pas de I, L, O, U pour éviter les confusions à la lecture.
    private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

    private IdentifiantElevePlateforme(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    /// <summary>Tirage aléatoire ; l'unicité est garantie par l'index unique en base (nouveau tirage en cas de collision).</summary>
    public static IdentifiantElevePlateforme Generer()
    {
        Span<char> code = stackalloc char[8];
        for (var i = 0; i < code.Length; i++)
        {
            code[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }

        return new IdentifiantElevePlateforme($"EL-{new string(code[..4])}-{new string(code[4..])}");
    }

    public static Result<IdentifiantElevePlateforme> Depuis(string valeur)
    {
        var normalise = (valeur ?? string.Empty).Trim().ToUpperInvariant();
        var valide = normalise.Length == 12 && normalise.StartsWith("EL-", StringComparison.Ordinal) && normalise[7] == '-'
            && normalise[3..7].All(c => Alphabet.Contains(c, StringComparison.Ordinal)) && normalise[8..].All(c => Alphabet.Contains(c, StringComparison.Ordinal));
        return valide ? new IdentifiantElevePlateforme(normalise) : IdentiteEleveErrors.IdentifiantInvalide;
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
