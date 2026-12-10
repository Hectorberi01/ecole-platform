using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Echanges;

namespace Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;

[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record ListerEcolesClientesQuery(Pagination Pagination, StatutEcoleClienteDto? Statut = null, string? Recherche = null)
    : IQuery<Result<Page<EcoleClienteDto>>>;
