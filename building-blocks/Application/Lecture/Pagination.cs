namespace BuildingBlocks.Application.Lecture;

/// <summary>Page demandée (à partir de 1) et taille (1 à 200, 50 par défaut).</summary>
public sealed record Pagination(int Page = 1, int Taille = Pagination.TailleParDefaut)
{
    public const int TailleParDefaut = 50;

    public const int TailleMaximale = 200;

    public int Saut => (Page - 1) * Taille;
}
