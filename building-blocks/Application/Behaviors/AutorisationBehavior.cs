using System.Collections.Concurrent;
using System.Reflection;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;

namespace BuildingBlocks.Application.Behaviors;

/// <summary>Vérifie le rôle de l'auteur dans l'école courante. Une requête sans attribut est refusée (refus par défaut).</summary>
internal sealed class AutorisationBehavior<TRequest, TResponse>(IServiceProvider services) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private static readonly ConcurrentDictionary<Type, (bool Public, AutoriserAttribute? Autoriser)> Regles = new();

    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        var (estPublic, autoriser) = Regles.GetOrAdd(typeof(TRequest), static t => (t.GetCustomAttribute<PublicAttribute>() is not null, t.GetCustomAttribute<AutoriserAttribute>()));
        if (estPublic)
        {
            return next();
        }

        if (autoriser is null)
        {
            throw new AccesRefuseException($"{typeof(TRequest).Name} ne déclare aucun rôle autorisé.");
        }

        var utilisateur = (IUtilisateurCourant?)services.GetService(typeof(IUtilisateurCourant))
            ?? throw new InvalidOperationException("IUtilisateurCourant n'est pas enregistré.");
        if (utilisateur.EstSysteme)
        {
            return autoriser.Systeme ? next() : throw new AccesRefuseException($"{typeof(TRequest).Name} exige un utilisateur.");
        }

        if (!utilisateur.EstAuthentifie)
        {
            throw new AccesRefuseException("Utilisateur non authentifié.", authentifie: false);
        }

        return autoriser.Roles.Count == 0 || utilisateur.AUnDe(autoriser.Roles) ? next() : throw new AccesRefuseException($"Rôle insuffisant pour {typeof(TRequest).Name}.");
    }
}
