using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using Scolarite.Application.Abstractions;
using Scolarite.Tests.Api;

namespace Scolarite.Tests.Infrastructure;

/// <summary>Lecteur Excel réel (ClosedXML) : en-têtes de la première ligne, lignes vides ignorées.</summary>
public sealed class AdaptateursTests(ScolariteApi api) : IClassFixture<ScolariteApi>
{
    [Fact]
    public async Task Le_lecteur_excel_rend_une_ligne_par_eleve_indexee_par_les_en_tetes()
    {
        using var classeur = new XLWorkbook();
        var feuille = classeur.Worksheets.Add("Élèves");
        feuille.Cell(1, 1).Value = "Nom";
        feuille.Cell(1, 2).Value = "Prénoms";
        feuille.Cell(2, 1).Value = "Houngbédji";
        feuille.Cell(2, 2).Value = "Afi";
        feuille.Cell(4, 1).Value = "Dossou";
        feuille.Cell(4, 2).Value = "Koffi";
        using var flux = new MemoryStream();
        classeur.SaveAs(flux);
        flux.Position = 0;

        // Le lecteur réel est enregistré avant la doublure des tests d'API.
        var lignes = await api.Services.GetServices<ILecteurExcel>().First().LireAsync(flux, TestContext.Current.CancellationToken);

        lignes.Count.ShouldBe(2);
        lignes[0]["prénoms"].ShouldBe("Afi");
        lignes[1]["Nom"].ShouldBe("Dossou");
    }
}
