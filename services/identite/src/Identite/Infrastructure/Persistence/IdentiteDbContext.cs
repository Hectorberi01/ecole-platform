using BuildingBlocks.Persistence;
using BuildingBlocks.Persistence.Conventions;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Identite.Infrastructure.Persistence;

/// <summary>Base identite_db : comptes, rôles, écoles, OTP, sessions, tables OpenIddict, outbox et inbox. Service global : hors RLS.</summary>
public sealed class IdentiteDbContext(DbContextOptions<IdentiteDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Une attribution en vigueur unique par (utilisateur, rôle, école, classe).</summary>
    public override IEnumerable<string> SqlApresMigration =>
    [
        // Index unique filtré : SQL Server tient deux NULL pour égaux, une école ou une classe absente compte donc une seule fois.
        """
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'ux_attributions_roles_en_vigueur' AND object_id = OBJECT_ID(N'dbo.attributions_roles'))
            CREATE UNIQUE INDEX ux_attributions_roles_en_vigueur
            ON dbo.attributions_roles (utilisateur_id, role, ecole_id, classe_id)
            WHERE etat <> N'Retiree'
        """,
    ];

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.UseOpenIddict();
        foreach (var type in modelBuilder.Model.GetEntityTypes().Where(t => t.ClrType.Namespace?.StartsWith("OpenIddict", StringComparison.Ordinal) == true))
        {
            type.SetTableName(ConventionsEcole.Snake(type.GetTableName()!).Replace("open_iddict", "openiddict", StringComparison.Ordinal));
        }
    }
}
