using ClosedXML.Excel;
using Scolarite.Application.Abstractions;

namespace Scolarite.Infrastructure.Adapters.Excel;

/// <summary>Première feuille d'un .xlsx : la ligne 1 donne les clés, chaque ligne suivante non vide un dictionnaire.</summary>
internal sealed class LecteurExcel : ILecteurExcel
{
    public const int LignesMaximum = 5000;

    public Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> LireAsync(Stream fichier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fichier);
        return Task.Run(() =>
        {
            using var classeur = new XLWorkbook(fichier);
            var feuille = classeur.Worksheets.First();
            var plage = feuille.RangeUsed();
            if (plage is null)
            {
                return (IReadOnlyList<IReadOnlyDictionary<string, string>>)[];
            }

            var entetes = plage.FirstRow().Cells().Select(c => (Colonne: c.Address.ColumnNumber, Nom: c.GetString().Trim()))
                .Where(e => e.Nom.Length > 0).ToList();
            var lignes = new List<IReadOnlyDictionary<string, string>>();
            foreach (var ligne in plage.RowsUsed().Skip(1).Take(LignesMaximum))
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Cellules lues formatées (dates, nombres) telles que vues dans Excel.
                var valeurs = entetes.ToDictionary(e => e.Nom, e => feuille.Cell(ligne.RowNumber(), e.Colonne).GetFormattedString().Trim(), StringComparer.OrdinalIgnoreCase);
                if (valeurs.Values.Any(v => v.Length > 0))
                {
                    lignes.Add(valeurs);
                }
            }

            return lignes;
        }, cancellationToken);
    }
}
