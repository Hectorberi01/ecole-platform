using BuildingBlocks.Domain;

namespace Communication.Tests.Domain;

public sealed class TenantOwnedRulesTests
{
    [Fact]
    public void Le_tenant_d_une_entite_ne_se_modifie_pas_de_l_exterieur()
    {
        var tenantOwned = typeof(AssemblyMarker).Assembly.GetTypes()
            .Where(t => typeof(ITenantOwned).IsAssignableFrom(t) && t.IsClass);

        foreach (var type in tenantOwned)
        {
            var setter = type.GetProperty(nameof(ITenantOwned.TenantId))?.SetMethod;
            (setter is null || !setter.IsPublic).ShouldBeTrue($"{type.Name}.TenantId a un setter public.");
        }
    }
}
