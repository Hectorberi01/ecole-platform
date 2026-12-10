using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.IntegrationTests;

public sealed class TestDbContext(DbContextOptions<TestDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    public DbSet<Cours> Cours => Set<Cours>();

    public DbSet<Reception> Receptions => Set<Reception>();
}
