using BuildingBlocks.Domain;

namespace Administratif.Domain.Examens;

/// <summary>Mention d'un admis : Passable (10), Assez bien (12), Bien (14), Très bien (16).</summary>
public sealed class Mention : ValueObject
{
    private Mention(string libelle) => Libelle = libelle;

    public string Libelle { get; }

    /// <summary>Nulle sous 10 : pas de mention pour un ajourné.</summary>
    public static Mention? Pour(decimal moyenne) => moyenne switch
    {
        >= 16 => new Mention("Tres bien"),
        >= 14 => new Mention("Bien"),
        >= 12 => new Mention("Assez bien"),
        >= 10 => new Mention("Passable"),
        _ => null,
    };

    public override string ToString() => Libelle;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Libelle;
    }
}
