using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.BulletinsExternes;

/// <summary>École qui a émis le bulletin : sur la plateforme (identifiant connu) ou non (nom seulement).</summary>
public sealed class EcoleOrigine : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private EcoleOrigine()
    {
    }
#pragma warning restore CS8618

    private EcoleOrigine(Guid? ecole, string nom)
    {
        Ecole = ecole;
        Nom = nom;
    }

    public Guid? Ecole { get; }

    public string Nom { get; }

    public bool SurLaPlateforme => Ecole is not null;

    public static Result<EcoleOrigine> Depuis(Guid? ecole, string nom) =>
        string.IsNullOrWhiteSpace(nom) ? BulletinsExternesErrors.EcoleObligatoire : new EcoleOrigine(ecole, nom.Trim());

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Ecole;
        yield return Nom;
    }
}
