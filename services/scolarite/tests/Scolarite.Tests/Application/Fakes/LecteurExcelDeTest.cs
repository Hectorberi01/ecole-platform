using Scolarite.Application.Abstractions;

namespace Scolarite.Tests.Application.Fakes;

/// <summary>Fichier texte : en-têtes puis lignes, séparateur « ; ».</summary>
public sealed class LecteurExcelDeTest : ILecteurExcel
{
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> LireAsync(Stream fichier, CancellationToken cancellationToken)
    {
        using var lecteur = new StreamReader(fichier);
        var lignes = (await lecteur.ReadToEndAsync(cancellationToken)).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var entetes = lignes[0].Trim().Split(';');
        return lignes.Skip(1)
            .Select(l => (IReadOnlyDictionary<string, string>)entetes.Zip(l.Trim().Split(';')).ToDictionary(c => c.First, c => c.Second))
            .ToList();
    }
}
