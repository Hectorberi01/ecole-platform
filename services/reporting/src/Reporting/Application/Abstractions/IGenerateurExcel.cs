namespace Reporting.Application.Abstractions;

/// <summary>Classeur d'une feuille : en-têtes puis lignes.</summary>
public interface IGenerateurExcel
{
    Task<byte[]> GenererAsync(string feuille, IReadOnlyList<string> colonnes, IReadOnlyList<IReadOnlyList<object?>> lignes, CancellationToken cancellationToken);
}
