using BuildingBlocks.Testing;
using Administratif.Tests.Api;

namespace Administratif.Tests.Infrastructure;

/// <summary>Adaptateurs de l'Infrastructure rendus pour de vrai (QuestPDF, ClosedXML), sans conteneur.</summary>
public sealed class AdaptateursTests(AdministratifApi api) : IClassFixture<AdministratifApi>
{
    [Fact]
    public void Le_gabarit_pdf_rend_un_document()
    {
        var modele = new
        {
            Type = "CertificatDeScolarite",
            Numero = "CS-2026-00001",
            Champs = new Dictionary<string, string>(StringComparer.Ordinal) { ["Nom"] = "Houngbédji", ["Prénoms"] = "Afi", ["Classe"] = "6e A" },
            Qr = "https://ecole.bj/api/administratif/v1/documents/verification/abc",
        };

        GabaritsPdf.EstUnPdf(GabaritsPdf.Rendre(api.Services, "administratif/document", modele)).ShouldBeTrue();
    }
}
