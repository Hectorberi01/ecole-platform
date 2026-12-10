namespace BuildingBlocks.Application.Messaging;

/// <summary>Étape du pipeline exécutée autour du handler (validation, logs, transaction).</summary>
public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}
