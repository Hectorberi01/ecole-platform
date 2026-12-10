using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Infrastructure.Persistence;

/// <summary>Base reporting_db : une table par projection (tenant_id), annuaire des groupes, outbox et inbox.</summary>
public sealed class ReportingDbContext(DbContextOptions<ReportingDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Vue consolidée du fondateur : lecture des écoles listées dans app.tenant_ids, en plus de l'école courante.</summary>
    public override IEnumerable<string> SqlApresMigration =>
        Model.GetEntityTypes()
            .Where(t => t.ClrType.Namespace == "Reporting.Domain.Projections")
            .Select(t => t.GetTableName()!)
            .SelectMany(table => new[]
            {
                $"DROP POLICY IF EXISTS groupe_fondateur ON {table}",
                $"CREATE POLICY groupe_fondateur ON {table} FOR SELECT USING (tenant_id = ANY (string_to_array(NULLIF(current_setting('app.tenant_ids', true), ''), ',')::uuid[]))",
            });
}
