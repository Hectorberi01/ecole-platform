using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.Application.Behaviors;

/// <summary>Enregistre l'unité de travail après une commande réussie (agrégat + outbox dans la même transaction).</summary>
internal sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork, IEnumerable<ITransactionCommande> transactions)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (request is not ICommandBase)
        {
            return await next();
        }

        // Sans transaction de base (tests en mémoire) : simple enregistrement.
        if (transactions.LastOrDefault() is not { } transaction)
        {
            return await ExecuterAsync(next, cancellationToken);
        }

        TResponse response = default!;
        await transaction.ExecuterAsync(async () => response = await ExecuterAsync(next, cancellationToken), cancellationToken);
        return response;
    }

    private async Task<TResponse> ExecuterAsync(RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next();
        if (response is IResultBase { IsSuccess: false })
        {
            return response;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return response;
    }
}
