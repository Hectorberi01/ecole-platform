using System.Text.Json;
using BuildingBlocks.Adapters.Pdf;
using QuestPDF.Infrastructure;
using Reporting.Application.Exports.Commands.PlanifierExport;

namespace Reporting.Infrastructure.Adapters.Pdf;

/// <summary>Export tabulaire (impayés, effectifs) : titre, colonnes et lignes telles que calculées par l'Application.</summary>
internal sealed class GabaritExport : IGabaritPdf
{
    public string Nom => PlanifierExportCommand.GabaritPdf;

    public void Composer(IDocumentContainer document, JsonElement modele) =>
        document.PageA4(modele.Texte("Titre"), page => page.Tableau(
            modele.Liste("Colonnes").Select(c => c.Texte()).ToList(),
            modele.Liste("Lignes").Select(l => (IReadOnlyList<string>)l.EnumerateArray().Select(v => v.Texte()).ToList())));
}
