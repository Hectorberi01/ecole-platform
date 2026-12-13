using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EcoleService.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EcoleServiceDbContext>
{
    public EcoleServiceDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<EcoleServiceDbContext>()
            .UseSqlServer("Server=localhost;Database=srvdbname_db;TrustServerCertificate=True", sql => sql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        return new EcoleServiceDbContext(options, new NoTenant());
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
