namespace BuildingBlocks.Application.Lecture;

/// <summary>Résultat paginé d'une requête de lecture.</summary>
public sealed record Page<T>(IReadOnlyCollection<T> Elements, int Total, int Numero, int Taille)
{
    public int NombreDePages => Taille == 0 ? 0 : (Total + Taille - 1) / Taille;
}
