using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Scolarite.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ScolariteDbContext>
{
    public ScolariteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ScolariteDbContext>()
            .UseSqlServer("Server=localhost;Database=scolarite_db;TrustServerCertificate=True", sql => sql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        return new ScolariteDbContext(options, new NoTenant());
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
