using BuildingBlocks.Testing;
using Rh.Tests.Api;

namespace Rh.Tests.Infrastructure;

/// <summary>Adaptateurs de l'Infrastructure rendus pour de vrai (QuestPDF, ClosedXML), sans conteneur.</summary>
public sealed class AdaptateursTests(RhApi api) : IClassFixture<RhApi>
{
    [Fact]
    public void Le_gabarit_pdf_rend_un_document()
    {
        var modele = new
        {
            Employe = "Koffi Adjovi",
            Annee = 2026,
            Mois = 10,
            SalaireBase = 150_000L,
            Primes = new[] { new { Libelle = "Ancienneté", Montant = 10_000L } },
            Retenues = new[] { new { Libelle = "CNSS", Montant = 5_400L } },
            Avances = 20_000L,
            Brut = 160_000L,
            Net = 134_600L,
        };

        GabaritsPdf.EstUnPdf(GabaritsPdf.Rendre(api.Services, "rh/bulletin-de-paie", modele)).ShouldBeTrue();
    }
}
