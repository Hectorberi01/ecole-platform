using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Rh.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RhDbContext>
{
    public RhDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RhDbContext>()
            .UseSqlServer("Server=localhost;Database=rh_db;TrustServerCertificate=True", sql => sql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        // Clé factice : seul le modèle sert, aucune donnée n'est lue.
        return new RhDbContext(options, new NoTenant(), new Securite.ChiffrementMontants(new byte[32]));
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
