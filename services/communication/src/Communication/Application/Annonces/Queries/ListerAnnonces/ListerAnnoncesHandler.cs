using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;

namespace Communication.Application.Annonces.Queries.ListerAnnonces;

internal sealed class ListerAnnoncesHandler(ILecteurCommunication lecteur, IUtilisateurCourant courant) : IQueryHandler<ListerAnnoncesQuery, Result<IReadOnlyList<AnnonceDto>>>
{
    public async Task<Result<IReadOnlyList<AnnonceDto>>> Handle(ListerAnnoncesQuery request, CancellationToken cancellationToken)
    {
        var annonces = await lecteur.AnnoncesAsync(cancellationToken);
        if (courant.AUnDe(Roles.Personnel))
        {
            return Result.Success(annonces);
        }

        var parent = courant.A(Roles.Parent) || courant.A(Roles.ParentHistorique);
        var classes = (await lecteur.ClassesDesElevesAsync(courant.ElevesAccessibles ?? [], cancellationToken)).ToHashSet();
        IReadOnlyList<AnnonceDto> visibles = annonces
            .Where(a => a.Cible switch
            {
                "Ecole" => true,
                "Parents" => parent,
                "Classes" => a.Classes.Any(classes.Contains),
                _ => false,
            })
            .ToList();
        return Result.Success(visibles);
    }
}
