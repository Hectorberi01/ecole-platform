using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Application.Echanges;

namespace Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;

internal sealed class ListerEcolesClientesHandler(ILecteurPlateforme lecteur) : IQueryHandler<ListerEcolesClientesQuery, Result<Page<EcoleClienteDto>>>
{
    public async Task<Result<Page<EcoleClienteDto>>> Handle(ListerEcolesClientesQuery request, CancellationToken cancellationToken) =>
        await lecteur.EcolesClientesAsync(request.Statut?.VersDomaine(), request.Recherche?.Trim(), request.Pagination, cancellationToken);
}
