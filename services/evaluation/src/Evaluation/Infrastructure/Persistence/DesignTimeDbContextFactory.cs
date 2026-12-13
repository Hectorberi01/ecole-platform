using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Evaluation.Infrastructure.Persistence;

/// <summary>Utilisée uniquement par dotnet ef pour générer les migrations.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EvaluationDbContext>
{
    public EvaluationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<EvaluationDbContext>()
            .UseSqlServer("Server=localhost;Database=evaluation_db;TrustServerCertificate=True", sql => sql.MigrationsHistoryTable("__ef_migrations_history"))
            .Options;
        return new EvaluationDbContext(options, new NoTenant());
    }

    private sealed class NoTenant : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
