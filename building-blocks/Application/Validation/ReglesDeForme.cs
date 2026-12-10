using FluentValidation;

namespace BuildingBlocks.Application.Validation;

/// <summary>
/// Règle de validation de la plateforme : le domaine porte les règles métier (objets valeur, Result) ;
/// FluentValidation ne vérifie que la forme de ce que le domaine ne voit pas (listes, fichiers, pagination).
/// </summary>
public static class ReglesDeForme
{
    public const long TaillePieceMaximale = 5 * 1024 * 1024;

    public static readonly IReadOnlySet<string> ExtensionsPiece = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".pdf", ".jpg", ".jpeg", ".png" };

    /// <summary>Liste présente, non vide, d'au plus max éléments.</summary>
    public static IRuleBuilderOptions<T, IReadOnlyList<TElement>> ListeSaisie<T, TElement>(this IRuleBuilder<T, IReadOnlyList<TElement>> regle, int max) =>
        regle.NotEmpty().Must(l => l.Count <= max).WithMessage($"Au plus {max} éléments.");

    /// <summary>Aucune clé en double (un élève saisi deux fois, par exemple).</summary>
    public static IRuleBuilderOptions<T, IReadOnlyList<TElement>> SansDoublon<T, TElement, TCle>(this IRuleBuilder<T, IReadOnlyList<TElement>> regle, Func<TElement, TCle> cle) =>
        regle.Must(l => l is null || l.Select(cle).Distinct().Count() == l.Count).WithMessage("Un même élément est saisi deux fois.");

    /// <summary>Pièce jointe : PDF ou image, 5 Mo au plus (taille vérifiée quand le flux la connaît).</summary>
    public static bool PieceAcceptable(Stream? piece, string? nom) =>
        piece is null
        || (nom is not null && ExtensionsPiece.Contains(Path.GetExtension(nom)) && (!piece.CanSeek || piece.Length <= TaillePieceMaximale));
}
