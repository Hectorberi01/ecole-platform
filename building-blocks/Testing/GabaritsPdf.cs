using System.Text.Json;
using BuildingBlocks.Adapters.Pdf;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Fluent;

namespace BuildingBlocks.Testing;

/// <summary>Rend un gabarit PDF réel enregistré par l'Infrastructure du service (les tests d'API remplacent le générateur, pas les gabarits).</summary>
public static class GabaritsPdf
{
    public static byte[] Rendre(IServiceProvider services, string nom, object modele)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(modele);
        var gabarit = services.GetServices<IGabaritPdf>().Single(g => g.Nom == nom);
        var json = JsonSerializer.SerializeToElement(modele, modele.GetType());
        return Document.Create(document => gabarit.Composer(document, json)).GeneratePdf();
    }

    public static bool EstUnPdf(byte[] contenu) => contenu is [(byte)'%', (byte)'P', (byte)'D', (byte)'F', ..];
}
