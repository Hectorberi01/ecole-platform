using BuildingBlocks.Application.Lecture;
using Plateforme.Application.Abonnements.Queries.ListerOffres;
using Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;
using Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Application.Abstractions;

/// <summary>Modèles de lecture (SQL, sans agrégat).</summary>
public interface ILecteurPlateforme
{
    Task<Page<EcoleClienteDto>> EcolesClientesAsync(StatutEcoleCliente? statut, string? recherche, Pagination pagination, CancellationToken cancellationToken);

    Task<ConsommationDto> ConsommationAsync(Guid ecole, DateOnly mois, CancellationToken cancellationToken);

    Task<IReadOnlyList<OffreDto>> OffresAsync(CancellationToken cancellationToken);
}
