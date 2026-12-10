using System.Text;
using System.Text.Json;
using BuildingBlocks.Application.Documents;

namespace BuildingBlocks.Testing;

/// <summary>« PDF » lisible : gabarit puis modèle en JSON. Garde les rendus demandés.</summary>
public sealed class GenerateurPdfDeTest : IGenerateurPdf
{
    private readonly List<(string Gabarit, object Modele)> _rendus = [];

    public IReadOnlyList<(string Gabarit, object Modele)> Rendus => _rendus;

    public Task<byte[]> GenererAsync<TModele>(string gabarit, TModele modele, CancellationToken cancellationToken)
        where TModele : notnull
    {
        _rendus.Add((gabarit, modele));
        return Task.FromResult(Encoding.UTF8.GetBytes(gabarit + "\n" + JsonSerializer.Serialize(modele)));
    }
}
