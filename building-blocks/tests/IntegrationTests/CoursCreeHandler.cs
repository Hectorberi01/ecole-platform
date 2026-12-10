using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;

namespace BuildingBlocks.IntegrationTests;

public sealed class CoursCreeHandler(IIntegrationEventPublisher publisher) : IDomainEventHandler<CoursCree>
{
    public Task Handle(CoursCree domainEvent, CancellationToken cancellationToken)
    {
        publisher.Publish(TestEvents.CoursCree, domainEvent.CoursId.ToString(), new CoursCreeV1(domainEvent.CoursId, domainEvent.Nom));
        return Task.CompletedTask;
    }
}
