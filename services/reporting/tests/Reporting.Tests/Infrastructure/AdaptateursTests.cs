using BuildingBlocks.Testing;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using Reporting.Application.Abstractions;
using Reporting.Tests.Api;

namespace Reporting.Tests.Infrastructure;

/// <summary>Adaptateurs de l'Infrastructure rendus pour de vrai (QuestPDF, ClosedXML), sans conteneur.</summary>
public sealed class AdaptateursTests(ReportingApi api) : IClassFixture<ReportingApi>
{
    [Fact]
    public void Le_gabarit_pdf_rend_un_document()
    {
        var modele = new
        {
            Titre = "Impayes",
            Colonnes = new[] { "Élève", "Classe", "Attendu", "Payé", "Reste dû" },
            Lignes = new[] { new object?[] { "Afi Houngbédji", "6e A", 150_000L, 50_000L, 100_000L } },
        };

        GabaritsPdf.EstUnPdf(GabaritsPdf.Rendre(api.Services, "reporting/export", modele)).ShouldBeTrue();
    }

    [Fact]
    public async Task Le_classeur_excel_porte_les_en_tetes_et_les_valeurs_typees()
    {
        // Le générateur réel est enregistré avant la doublure des tests d'API.
        var excel = api.Services.GetServices<IGenerateurExcel>().First();

        var contenu = await excel.GenererAsync("Impayes", ["Élève", "Reste dû"], [["Afi Houngbédji", 100_000L]], TestContext.Current.CancellationToken);

        using var classeur = new XLWorkbook(new MemoryStream(contenu));
        var feuille = classeur.Worksheet("Impayes");
        feuille.Cell(1, 2).GetString().ShouldBe("Reste dû");
        feuille.Cell(2, 2).GetValue<long>().ShouldBe(100_000L);
    }
}
