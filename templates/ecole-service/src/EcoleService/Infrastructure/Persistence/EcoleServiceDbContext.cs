using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace EcoleService.Infrastructure.Persistence;

/// <summary>Base srvdbname_db : agrégats du service, outbox et inbox.</summary>
public sealed class EcoleServiceDbContext(DbContextOptions<EcoleServiceDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext);
