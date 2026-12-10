using BuildingBlocks.Domain;

namespace Communication.Domain.Quotas;

/// <summary>Segments SMS encore envoyables ; jamais négatif.</summary>
public sealed class SoldeSms : ValueObject
{
    private SoldeSms(int valeur) => Valeur = valeur;

    public static SoldeSms Zero { get; } = new(0);

    internal static SoldeSms De(int valeur) => new(valeur);

    public int Valeur { get; }

    public bool PermetDEnvoyer(int segments) => segments <= Valeur;

    internal SoldeSms Plus(int segments) => new(checked(Valeur + segments));

    internal SoldeSms Moins(int segments) => new(Valeur - segments);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
