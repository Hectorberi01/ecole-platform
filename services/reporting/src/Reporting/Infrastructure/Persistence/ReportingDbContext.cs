using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Infrastructure.Persistence;

/// <summary>Base reporting_db : une table par projection (tenant_id), annuaire des groupes, outbox et inbox.</summary>
public sealed class ReportingDbContext(DbContextOptions<ReportingDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Clé de SESSION_CONTEXT : écoles du groupe lisibles par le fondateur, séparées par des virgules.</summary>
    public const string CleEcolesDuGroupe = "tenant_ids";

    /// <summary>Vue consolidée du fondateur : lecture des écoles listées dans SESSION_CONTEXT(N'tenant_ids'), en plus de l'école courante.</summary>
    public override IEnumerable<string> SqlApresMigration =>
        Model.GetEntityTypes()
            .Where(t => t.ClrType.Namespace == "Reporting.Domain.Projections")
            .Select(t => t.GetTableName()!)
            .Distinct(StringComparer.Ordinal)
            .Select(table => RowLevelSecurity.EnableAvecLectureSql(
                table,
                [],
                $"CHARINDEX(N',' + CAST(@tenant_id AS nchar(36)) + N',', N',' + UPPER(CAST(SESSION_CONTEXT(N'{CleEcolesDuGroupe}') AS nvarchar(4000))) + N',') > 0"));
}
