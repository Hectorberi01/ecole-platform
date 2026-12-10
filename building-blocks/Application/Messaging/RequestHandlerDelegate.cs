namespace BuildingBlocks.Application.Messaging;

public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();
