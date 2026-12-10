using ClosedXML.Excel;
using Reporting.Application.Abstractions;

namespace Reporting.Infrastructure.Adapters.Excel;

/// <summary>Classeur .xlsx d'une feuille : en-têtes en gras, filtres, colonnes ajustées.</summary>
internal sealed class GenerateurExcel : IGenerateurExcel
{
    public Task<byte[]> GenererAsync(string feuille, IReadOnlyList<string> colonnes, IReadOnlyList<IReadOnlyList<object?>> lignes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(colonnes);
        ArgumentNullException.ThrowIfNull(lignes);

        // ClosedXML est synchrone et coûteux en calcul : hors du fil de la requête.
        return Task.Run(() =>
        {
            using var classeur = new XLWorkbook();
            var ws = classeur.Worksheets.Add(feuille.Length > 31 ? feuille[..31] : feuille);
            for (var c = 0; c < colonnes.Count; c++)
            {
                ws.Cell(1, c + 1).Value = colonnes[c];
            }

            for (var l = 0; l < lignes.Count; l++)
            {
                for (var c = 0; c < lignes[l].Count; c++)
                {
                    ws.Cell(l + 2, c + 1).Value = XLCellValue.FromObject(lignes[l][c]);
                }
            }

            ws.Row(1).Style.Font.Bold = true;
            ws.Range(1, 1, Math.Max(1, lignes.Count + 1), Math.Max(1, colonnes.Count)).SetAutoFilter();
            ws.Columns().AdjustToContents();
            using var flux = new MemoryStream();
            classeur.SaveAs(flux);
            return flux.ToArray();
        }, cancellationToken);
    }
}
