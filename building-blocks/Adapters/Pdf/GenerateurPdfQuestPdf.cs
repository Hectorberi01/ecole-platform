using System.Text.Json;
using BuildingBlocks.Application.Documents;
using QuestPDF.Fluent;

namespace BuildingBlocks.Adapters.Pdf;

/// <summary>PDF par QuestPDF : le modèle de l'Application (objet anonyme) est passé au gabarit en JSON.</summary>
internal sealed class GenerateurPdfQuestPdf(IEnumerable<IGabaritPdf> gabarits) : IGenerateurPdf
{
    private readonly Dictionary<string, IGabaritPdf> _gabarits = gabarits.ToDictionary(g => g.Nom, StringComparer.Ordinal);

    public Task<byte[]> GenererAsync<TModele>(string gabarit, TModele modele, CancellationToken cancellationToken)
        where TModele : notnull
    {
        if (!_gabarits.TryGetValue(gabarit, out var choisi))
        {
            throw new InvalidOperationException($"Gabarit PDF inconnu : {gabarit}.");
        }

        var json = JsonSerializer.SerializeToElement(modele, modele.GetType());

        // Mise en page coûteuse en calcul : hors du fil de la requête.
        return Task.Run(() => Document.Create(document => choisi.Composer(document, json)).GeneratePdf(), cancellationToken);
    }
}
