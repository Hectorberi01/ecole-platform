using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Annonces;

/// <summary>Public de l'annonce ; Classes liste les ClasseId (Scolarite) quand Type vaut Classes.</summary>
public sealed class CibleAnnonce : ValueObject
{
    private CibleAnnonce(TypeCible type, IReadOnlyCollection<Guid> classes)
    {
        Type = type;
        Classes = classes;
    }

    public TypeCible Type { get; }

    public IReadOnlyCollection<Guid> Classes { get; }

    public static Result<CibleAnnonce> Depuis(TypeCible type, IEnumerable<Guid>? classes = null)
    {
        var liste = (classes ?? Enumerable.Empty<Guid>()).Where(c => c != Guid.Empty).Distinct().ToList();
        if ((type == TypeCible.Classes) != (liste.Count > 0))
        {
            return AnnoncesErrors.CibleInvalide;
        }

        return new CibleAnnonce(type, liste.AsReadOnly());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        foreach (var classe in Classes.Order())
        {
            yield return classe;
        }
    }
}
