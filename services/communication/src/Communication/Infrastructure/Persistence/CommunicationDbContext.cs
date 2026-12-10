using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence;

/// <summary>Base communication_db : agrégats du service, outbox et inbox.</summary>
public sealed class CommunicationDbContext(DbContextOptions<CommunicationDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext);
