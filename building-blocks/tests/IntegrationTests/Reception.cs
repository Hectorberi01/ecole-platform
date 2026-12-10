using BuildingBlocks.Domain;

namespace BuildingBlocks.IntegrationTests;

public sealed class Reception : ITenantOwned
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid TenantId { get; init; }

    public Guid CoursId { get; init; }
}
