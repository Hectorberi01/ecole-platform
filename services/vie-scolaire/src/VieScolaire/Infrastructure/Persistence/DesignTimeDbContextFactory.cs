using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VieScolaire.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<VieScolaireDbContext>
{
    public VieScolaireDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<VieScolaireDbContext>()
            .UseSqlServer("Server=localhost;Database=vie_scolaire_db;TrustServerCertificate=True", sql => sql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        return new VieScolaireDbContext(options, new NoTenant());
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
