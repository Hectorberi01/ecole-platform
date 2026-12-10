using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace VieScolaire.Infrastructure.Persistence;

/// <summary>Base vie_scolaire_db : agrégats du service, outbox et inbox.</summary>
public sealed class VieScolaireDbContext(DbContextOptions<VieScolaireDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext);
