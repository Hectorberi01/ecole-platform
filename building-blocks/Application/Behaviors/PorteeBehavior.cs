using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;

namespace BuildingBlocks.Application.Behaviors;

/// <summary>
/// Portée parent et élève : sans rôle du personnel, l'élève visé doit figurer dans les élèves accessibles du jeton.
/// Le personnel garde ses contrôles propres (sa classe) dans les handlers.
/// </summary>
internal sealed class PorteeBehavior<TRequest, TResponse>(IServiceProvider services) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (request is not IConcerneEleve concerne)
        {
            return next();
        }

        var utilisateur = (IUtilisateurCourant?)services.GetService(typeof(IUtilisateurCourant));
        if (utilisateur is null || utilisateur.EstSysteme || utilisateur.AUnDe(Roles.Personnel) || utilisateur.A(Roles.AdminPlateforme))
        {
            return next();
        }

        var accessibles = utilisateur.ElevesAccessibles;
        return accessibles is null || accessibles.Contains(concerne.EleveId)
            ? next()
            : throw new AccesRefuseException("Cet élève n'est pas rattaché à votre compte.");
    }
}
