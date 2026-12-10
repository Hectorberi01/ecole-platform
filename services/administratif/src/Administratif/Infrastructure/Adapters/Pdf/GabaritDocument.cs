using System.Text.Json;
using Administratif.Application.Documents;
using BuildingBlocks.Adapters.Pdf;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Administratif.Infrastructure.Adapters.Pdf;

/// <summary>Document officiel (certificat, attestation...) : champs figés de l'élève et lien de vérification.</summary>
internal sealed class GabaritDocument : IGabaritPdf
{
    public string Nom => Delivrance.Gabarit;

    public void Composer(IDocumentContainer document, JsonElement modele) =>
        document.PageA4(modele.Texte("Type"), page =>
        {
            page.Spacing(4);
            page.Champ("Numéro", modele.Texte("Numero"));
            if (modele.TryGetProperty("Champs", out var champs) && champs.ValueKind == JsonValueKind.Object)
            {
                foreach (var champ in champs.EnumerateObject())
                {
                    page.Champ(champ.Name, champ.Value.Texte());
                }
            }

            page.Item().PaddingTop(20).Text("Vérification de l'authenticité :").SemiBold();
            page.Item().Text(modele.Texte("Qr")).FontSize(8);
        });
}
