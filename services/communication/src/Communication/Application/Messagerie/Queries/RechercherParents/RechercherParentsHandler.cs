using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Messagerie.Queries.RechercherParents;

internal sealed class RechercherParentsHandler(ILecteurCommunication lecteur) : IQueryHandler<RechercherParentsQuery, Result<IReadOnlyList<ParentDestinataireDto>>>
{
    public async Task<Result<IReadOnlyList<ParentDestinataireDto>>> Handle(RechercherParentsQuery request, CancellationToken cancellationToken)
    {
        var recherche = request.Recherche?.Trim() ?? string.Empty;
        return recherche.Length < 2 ? Result.Success<IReadOnlyList<ParentDestinataireDto>>([]) : Result.Success(await lecteur.ParentsAsync(recherche, cancellationToken));
    }
}
