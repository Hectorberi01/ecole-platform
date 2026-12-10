using BuildingBlocks.Application.Abstractions;

namespace BuildingBlocks.IntegrationTests;

public sealed class CoursCreeV1Handler(TestDbContext db) : IIntegrationEventHandler<CoursCreeV1>
{
    public Task HandleAsync(CoursCreeV1 data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        db.Receptions.Add(new Reception { TenantId = context.TenantId, CoursId = data.CoursId });
        return Task.CompletedTask;
    }
}
