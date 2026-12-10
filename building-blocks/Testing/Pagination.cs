using BuildingBlocks.Application.Lecture;

namespace BuildingBlocks.Testing;

public static class PaginationEnMemoire
{
    /// <summary>Découpe une liste déjà triée comme le ferait la requête SQL.</summary>
    public static Page<T> Paginer<T>(this IEnumerable<T> source, Pagination pagination)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var tous = source.ToList();
        return new Page<T>(tous.Skip(pagination.Saut).Take(pagination.Taille).ToList(), tous.Count, pagination.Page, pagination.Taille);
    }
}
