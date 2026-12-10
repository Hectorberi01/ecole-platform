using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Comptes;

/// <summary>Adresse e-mail en minuscules ; contrôle de forme simple (la preuve de possession se fait par lien).</summary>
public sealed class Email : ValueObject
{
    public const int LongueurMaximale = 254;

    private Email(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<Email> Depuis(string saisie)
    {
        var email = (saisie ?? string.Empty).Trim().ToLowerInvariant();
        var arobase = email.IndexOf('@', StringComparison.Ordinal);
        var valide = email.Length <= LongueurMaximale && arobase > 0 && arobase == email.LastIndexOf('@')
            && email.IndexOf('.', arobase) > arobase + 1 && !email.EndsWith('.') && !email.Any(char.IsWhiteSpace);
        return valide ? new Email(email) : ComptesErrors.EmailInvalide;
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
