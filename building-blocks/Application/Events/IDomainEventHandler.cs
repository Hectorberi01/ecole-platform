using BuildingBlocks.Domain;

namespace BuildingBlocks.Application.Events;

/// <summary>Réagit à un événement de domaine avant l'enregistrement, dans la même transaction.</summary>
public interface IDomainEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
