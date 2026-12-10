using System.Text.RegularExpressions;
using BuildingBlocks.Persistence.Socle;
using Npgsql;
using Quartz;

namespace BuildingBlocks.Adapters.Taches;

/// <summary>Tables qrtz_ créées par le job de migration (rôle propriétaire) ; à l'exécution, Quartz ne fait que les valider.</summary>
internal sealed class SchemaQuartz : IEtapeMigration
{
    public const string Prefixe = "qrtz_";

    public async Task ExecuterAsync(string connexion, CancellationToken cancellationToken)
    {
        // Script fourni par Quartz : idempotent, ne supprime rien, instructions séparées par une ligne "--;;".
        var ressource = typeof(IScheduler).Assembly.GetManifestResourceStream("Quartz.Impl.AdoJobStore.Schema.create_postgres.sql")
            ?? throw new InvalidOperationException("Script de schéma Quartz introuvable.");
        using var lecteur = new StreamReader(ressource);
        var script = (await lecteur.ReadToEndAsync(cancellationToken)).Replace("{0}", Prefixe, StringComparison.Ordinal).Replace("{1}", Prefixe, StringComparison.Ordinal);

        await using var source = NpgsqlDataSource.Create(connexion);
        foreach (var instruction in Regex.Split(script, @"^--;;\s*$", RegexOptions.Multiline))
        {
            if (instruction.Split('\n').All(l => string.IsNullOrWhiteSpace(l) || l.TrimStart().StartsWith("--", StringComparison.Ordinal)))
            {
                continue;
            }

            await using var commande = source.CreateCommand(instruction);
            await commande.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
