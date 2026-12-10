using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Plateforme.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PlateformeDbContext>
{
    public PlateformeDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PlateformeDbContext>()
            .UseNpgsql("Host=localhost;Database=plateforme_db", npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        return new PlateformeDbContext(options, new NoTenant());
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
