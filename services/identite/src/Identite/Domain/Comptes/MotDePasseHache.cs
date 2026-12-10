using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Comptes;

/// <summary>Mot de passe DÉJÀ haché par l'infrastructure : le domaine ne voit jamais le mot de passe en clair.</summary>
public sealed class MotDePasseHache : ValueObject
{
    public const int LongueurMinimale = 32;

    private MotDePasseHache(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<MotDePasseHache> Depuis(string hache) =>
        !string.IsNullOrWhiteSpace(hache) && hache.Length >= LongueurMinimale && !hache.Any(char.IsWhiteSpace)
            ? new MotDePasseHache(hache)
            : ComptesErrors.MotDePasseHacheInvalide;

    public override string ToString() => "***";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
