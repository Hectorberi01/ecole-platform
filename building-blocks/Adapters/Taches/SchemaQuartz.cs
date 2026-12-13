using System.Text.RegularExpressions;
using BuildingBlocks.Persistence.Socle;
using Microsoft.Data.SqlClient;
using Quartz;

namespace BuildingBlocks.Adapters.Taches;

/// <summary>Tables qrtz_ créées par le job de migration (rôle propriétaire) ; à l'exécution, Quartz ne fait que les valider.</summary>
internal sealed partial class SchemaQuartz : IEtapeMigration
{
    public const string Prefixe = "qrtz_";

    public async Task ExecuterAsync(string connexion, CancellationToken cancellationToken)
    {
        // Script SQL Server fourni par Quartz : idempotent, ne supprime rien.
        var assembly = typeof(IScheduler).Assembly;
        var nom = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.Contains("sqlserver", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Script de schéma Quartz SQL Server introuvable parmi : {string.Join(", ", assembly.GetManifestResourceNames())}.");
        await using var ressource = assembly.GetManifestResourceStream(nom)!;
        using var lecteur = new StreamReader(ressource);
        var script = (await lecteur.ReadToEndAsync(cancellationToken)).Replace("{0}", Prefixe, StringComparison.Ordinal).Replace("{1}", Prefixe, StringComparison.Ordinal);

        await using var connection = new SqlConnection(connexion);
        await connection.OpenAsync(cancellationToken);
        foreach (var instruction in Separateur().Split(script))
        {
            if (instruction.Split('\n').All(l => string.IsNullOrWhiteSpace(l) || l.TrimStart().StartsWith("--", StringComparison.Ordinal)))
            {
                continue;
            }

            await using var commande = connection.CreateCommand();
#pragma warning disable CA2100 // Script embarqué dans l'assembly Quartz.
            commande.CommandText = instruction;
#pragma warning restore CA2100
            await commande.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    /// <summary>Instructions séparées par une ligne "--;;" ou "GO".</summary>
    [GeneratedRegex(@"^\s*(?:--;;|GO)\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex Separateur();
}
