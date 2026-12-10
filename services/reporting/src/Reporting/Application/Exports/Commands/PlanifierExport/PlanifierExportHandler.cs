using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;
using Reporting.Domain.Projections;

namespace Reporting.Application.Exports.Commands.PlanifierExport;

internal sealed class PlanifierExportHandler(
    IProjectionStore projections,
    IGenerateurExcel excel,
    IGenerateurPdf pdf,
    IStockageFichiers stockage,
    IUtilisateurCourant courant) : ICommandHandler<PlanifierExportCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(PlanifierExportCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(courant.RequireEcoleId());
        var (colonnes, lignes) = request.Type switch
        {
            TypeExport.Impayes => (
                (IReadOnlyList<string>)["Élève", "Classe", "Attendu", "Payé", "Reste dû"],
                (await projections.ListerAsync<SituationFinanciereEleve>(ecole, cancellationToken)).Where(s => s.EstEnImpaye)
                    .Select(s => (IReadOnlyList<object?>)[s.Eleve, s.Classe, s.Attendu.Amount, s.Paye.Amount, s.ResteDu.Amount]).ToList()),
            _ => (
                ["Classe", "Effectif", "Nouveaux", "Réinscrits", "Arrivés par transfert", "Partis par transfert"],
                (await projections.ListerAsync<EffectifClasse>(ecole, cancellationToken))
                    .Select(c => (IReadOnlyList<object?>)[c.Classe, c.Effectif, c.Nouveaux, c.Reinscrits, c.ArrivesParTransfert, c.PartisParTransfert]).ToList()),
        };

        var contenu = request.Format == FormatExport.Excel
            ? await excel.GenererAsync(request.Type.ToString(), colonnes, lignes, cancellationToken)
            : await pdf.GenererAsync(PlanifierExportCommand.GabaritPdf, new { Titre = request.Type.ToString(), Colonnes = colonnes, Lignes = lignes }, cancellationToken);
        var extension = request.Format == FormatExport.Excel ? "xlsx" : "pdf";
        var id = Guid.CreateVersion7();
        await using var flux = new MemoryStream(contenu);
        await stockage.EnregistrerAsync($"{Exports.Dossier(ecole.Value, courant.Id, id)}.{extension}", flux, request.Format == FormatExport.Excel ? Fichier.Excel : Fichier.Pdf, cancellationToken);
        return id;
    }
}
