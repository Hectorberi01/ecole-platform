using BuildingBlocks.Application.HorsLigne;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.Application.Behaviors;

/// <summary>Commande hors ligne déjà appliquée : renvoie la réponse enregistrée sans rejouer le handler.</summary>
internal sealed class IdempotenceBehavior<TRequest, TResponse>(IServiceProvider services) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (request is not ICommandeHorsLigne horsLigne)
        {
            return await next();
        }

        var journal = (IJournalCommandesHorsLigne?)services.GetService(typeof(IJournalCommandesHorsLigne))
            ?? throw new InvalidOperationException("IJournalCommandesHorsLigne n'est pas enregistré.");
        var dejaAppliquee = await journal.ReponseAsync(horsLigne.IdentifiantClient, cancellationToken);
        if (dejaAppliquee is not null)
        {
            return ReponsesHorsLigne.Relire<TResponse>(dejaAppliquee);
        }

        var reponse = await next();
        if (reponse is IResultBase { IsSuccess: true })
        {
            journal.Enregistrer(horsLigne.IdentifiantClient, typeof(TRequest).Name, ReponsesHorsLigne.Ecrire(reponse));
        }

        return reponse;
    }
}
