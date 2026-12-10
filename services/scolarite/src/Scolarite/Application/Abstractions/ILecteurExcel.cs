namespace Scolarite.Application.Abstractions;

/// <summary>Lit la première feuille : une ligne par élève, colonnes par nom d'en-tête (ligne 1).</summary>
public interface ILecteurExcel
{
    Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> LireAsync(Stream fichier, CancellationToken cancellationToken);
}
