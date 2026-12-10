namespace BuildingBlocks.Application.Messaging;

/// <summary>Médiateur maison : route une requête vers son handler à travers les behaviors.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
