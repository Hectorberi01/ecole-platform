using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Administratif.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AdministratifDbContext>
{
    public AdministratifDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AdministratifDbContext>()
            .UseSqlServer("Server=localhost;Database=administratif_db;TrustServerCertificate=True", sql => sql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        return new AdministratifDbContext(options, new NoTenant());
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
