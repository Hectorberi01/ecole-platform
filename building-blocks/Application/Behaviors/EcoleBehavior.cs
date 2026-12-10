using System.Collections.Concurrent;
using System.Reflection;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;

namespace BuildingBlocks.Application.Behaviors;

/// <summary>Exige une école dans le contexte, sauf pour les requêtes [SansEcole].</summary>
internal sealed class EcoleBehavior<TRequest, TResponse>(IServiceProvider services) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private static readonly ConcurrentDictionary<Type, bool> SansEcole = new();

    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (SansEcole.GetOrAdd(typeof(TRequest), static t => t.GetCustomAttribute<SansEcoleAttribute>() is not null))
        {
            return next();
        }

        var utilisateur = (IUtilisateurCourant?)services.GetService(typeof(IUtilisateurCourant));
        return utilisateur?.EcoleId is null ? throw new EcoleRequiseException() : next();
    }
}
