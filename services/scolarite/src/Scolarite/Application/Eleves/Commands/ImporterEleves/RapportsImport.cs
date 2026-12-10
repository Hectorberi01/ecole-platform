using System.Text;
using System.Text.Json;
using BuildingBlocks.Application.Documents;

namespace Scolarite.Application.Eleves.Commands.ImporterEleves;

/// <summary>Fichier importé et rapport rangés par école : imports/{ecole}/{import}/.</summary>
internal static class RapportsImport
{
    public static string Dossier(Guid ecole, Guid import) => $"imports/{ecole}/{import}";

    public static async Task EnregistrerAsync(IStockageFichiers stockage, Guid ecole, RapportImport rapport, CancellationToken cancellationToken)
    {
        using var contenu = new MemoryStream(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(rapport)));
        await stockage.EnregistrerAsync($"{Dossier(ecole, rapport.Id)}/rapport.json", contenu, "application/json", cancellationToken);
    }

    public static async Task<RapportImport?> LireAsync(IStockageFichiers stockage, Guid ecole, Guid import, CancellationToken cancellationToken)
    {
        await using var contenu = await stockage.OuvrirAsync($"{Dossier(ecole, import)}/rapport.json", cancellationToken);
        return contenu is null ? null : await JsonSerializer.DeserializeAsync<RapportImport>(contenu, cancellationToken: cancellationToken);
    }
}
