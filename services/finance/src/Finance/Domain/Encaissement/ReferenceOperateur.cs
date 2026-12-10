using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Encaissement;

/// <summary>Identifiant de la transaction chez l'opérateur Mobile Money : clé d'idempotence des webhooks.</summary>
public sealed class ReferenceOperateur : ValueObject
{
    private ReferenceOperateur(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<ReferenceOperateur> Depuis(string valeur) =>
        !string.IsNullOrWhiteSpace(valeur) && valeur.Trim().Length <= 64 && !valeur.Trim().Any(char.IsWhiteSpace)
            ? new ReferenceOperateur(valeur.Trim())
            : EncaissementErrors.ReferenceInvalide;

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
