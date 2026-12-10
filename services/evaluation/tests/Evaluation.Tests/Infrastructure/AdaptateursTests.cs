using BuildingBlocks.Testing;
using Evaluation.Tests.Api;

namespace Evaluation.Tests.Infrastructure;

/// <summary>Adaptateurs de l'Infrastructure rendus pour de vrai (QuestPDF, ClosedXML), sans conteneur.</summary>
public sealed class AdaptateursTests(EvaluationApi api) : IClassFixture<EvaluationApi>
{
    [Fact]
    public void Le_gabarit_pdf_rend_un_document()
    {
        var modele = new
        {
            Eleve = Guid.CreateVersion7(),
            Classe = Guid.CreateVersion7(),
            Periode = Guid.CreateVersion7(),
            Lignes = new[] { new { Matiere = "MATHS", Coefficient = 4, Moyenne = (decimal?)14.5m, Rang = (string?)"2", Appreciation = (string?)"Bien" }, new { Matiere = "SVT", Coefficient = 2, Moyenne = (decimal?)null, Rang = (string?)null, Appreciation = (string?)null } },
            MoyenneGenerale = 13.25m,
            Rang = "3",
        };

        GabaritsPdf.EstUnPdf(GabaritsPdf.Rendre(api.Services, "evaluation/bulletin", modele)).ShouldBeTrue();
    }
}
