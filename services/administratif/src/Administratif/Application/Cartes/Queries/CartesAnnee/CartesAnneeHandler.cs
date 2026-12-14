using Administratif.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Cartes.Queries.CartesAnnee;

internal sealed class CartesAnneeHandler(ICarteRepository cartes) : IQueryHandler<CartesAnneeQuery, Result<IReadOnlyList<CarteDto>>>
{
    public async Task<Result<IReadOnlyList<CarteDto>>> Handle(CartesAnneeQuery request, CancellationToken cancellationToken) =>
        (await cartes.DeLAnneeAsync(request.AnneeScolaireId, cancellationToken))
            .Select(c => new CarteDto(c.Id.Value, c.Eleve, c.Edition.Numero, c.Statut.ToString()))
            .ToList();
}
