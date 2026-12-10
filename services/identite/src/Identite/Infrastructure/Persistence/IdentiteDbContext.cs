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
        """
        CREATE UNIQUE INDEX IF NOT EXISTS ux_attributions_roles_en_vigueur
        ON attributions_roles (utilisateur_id, role, COALESCE(ecole_id, '00000000-0000-0000-0000-000000000000'), COALESCE(classe_id, '00000000-0000-0000-0000-000000000000'))
        WHERE etat <> 'Retiree'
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
