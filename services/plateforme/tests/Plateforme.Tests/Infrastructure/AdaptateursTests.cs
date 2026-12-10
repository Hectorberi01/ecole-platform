using BuildingBlocks.Testing;
using Plateforme.Tests.Api;

namespace Plateforme.Tests.Infrastructure;

/// <summary>Adaptateurs de l'Infrastructure rendus pour de vrai (QuestPDF, ClosedXML), sans conteneur.</summary>
public sealed class AdaptateursTests(PlateformeApi api) : IClassFixture<PlateformeApi>
{
    [Fact]
    public void Le_gabarit_pdf_rend_un_document()
    {
        var modele = new
        {
            Numero = "FAC-2026-00001",
            EmiseLe = new DateTimeOffset(2026, 10, 31, 6, 0, 0, TimeSpan.Zero),
            Echeance = new DateOnly(2026, 11, 30),
            Lignes = new[] { new { Libelle = "Abonnement du 01/09/2026 au 31/08/2027", Quantite = 120, PrixUnitaire = 3_000L, Total = 360_000L } },
            Total = 360_000L,
            Paye = 100_000L,
            ResteDu = 260_000L,
        };

        GabaritsPdf.EstUnPdf(GabaritsPdf.Rendre(api.Services, "plateforme/facture-saas", modele)).ShouldBeTrue();
    }
}
