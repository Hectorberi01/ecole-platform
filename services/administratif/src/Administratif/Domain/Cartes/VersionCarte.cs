using BuildingBlocks.Domain;

namespace Administratif.Domain.Cartes;

/// <summary>Numéro d'impression de la carte : une carte perdue est réimprimée en version suivante, l'ancienne ne passe plus.</summary>
public sealed class VersionCarte : ValueObject
{
    private VersionCarte(int numero) => Numero = numero;

    public static VersionCarte Premiere { get; } = new(1);

    public int Numero { get; }

    public VersionCarte Suivante() => new(Numero + 1);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Numero;
    }
}
