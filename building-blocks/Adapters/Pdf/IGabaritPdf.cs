using System.Text.Json;
using QuestPDF.Infrastructure;

namespace BuildingBlocks.Adapters.Pdf;

/// <summary>Gabarit PDF d'un service, désigné par son nom (ex. "evaluation/bulletin") ; le modèle arrive en JSON.</summary>
public interface IGabaritPdf
{
    string Nom { get; }

    void Composer(IDocumentContainer document, JsonElement modele);
}
