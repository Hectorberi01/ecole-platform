using BuildingBlocks.Domain;

namespace Identite.Domain.Autorisations;

/// <summary>Périmètre d'un rôle : la plateforme entière (Ecole nulle), une école, ou une classe de l'école.</summary>
public sealed class Portee : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Portee()
    {
    }
#pragma warning restore CS8618

    private Portee(EcoleId? ecole, Guid? classe)
    {
        Ecole = ecole;
        Classe = classe;
    }

    public static Portee Plateforme { get; } = new(null, null);

    public EcoleId? Ecole { get; }

    public Guid? Classe { get; }

    public bool EstPlateforme => Ecole is null;

    public static Portee DeLEcole(EcoleId ecole) => new(ecole, null);

    public static Portee DeLaClasse(EcoleId ecole, Guid classe) => new(ecole, classe);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Ecole;
        yield return Classe;
    }
}
