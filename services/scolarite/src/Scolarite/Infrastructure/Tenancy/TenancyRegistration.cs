using BuildingBlocks.Tenancy;

namespace Scolarite.Infrastructure.Tenancy;

internal static class TenancyRegistration
{
    /// <summary>Tenant résolu par claim JWT ou en-tête X-Tenant-Id posé par la gateway.</summary>
    public static IServiceCollection AddScolariteTenancy(this IServiceCollection services, IConfiguration configuration) =>
        services.AddTenancy(configuration);
}
