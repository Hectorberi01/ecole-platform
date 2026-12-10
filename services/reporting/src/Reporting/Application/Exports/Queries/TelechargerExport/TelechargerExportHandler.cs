using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Reporting.Application.Exports.Queries.TelechargerExport;

internal sealed class TelechargerExportHandler(IStockageFichiers stockage, IUtilisateurCourant courant) : IQueryHandler<TelechargerExportQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(TelechargerExportQuery request, CancellationToken cancellationToken)
    {
        var chemin = Exports.Dossier(courant.RequireEcoleId(), courant.RequireId(), request.ExportId);
        foreach (var (extension, type) in new[] { ("xlsx", Fichier.Excel), ("pdf", Fichier.Pdf) })
        {
            await using var flux = await stockage.OuvrirAsync($"{chemin}.{extension}", cancellationToken);
            if (flux is not null)
            {
                using var copie = new MemoryStream();
                await flux.CopyToAsync(copie, cancellationToken);
                return new Fichier($"export-{request.ExportId}.{extension}", type, copie.ToArray());
            }
        }

        return ReportingErrors.ExportIntrouvable;
    }
}
