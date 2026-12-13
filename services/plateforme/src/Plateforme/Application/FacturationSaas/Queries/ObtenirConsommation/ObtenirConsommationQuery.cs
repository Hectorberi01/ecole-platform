using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;

/// <summary>Consommation de l'école courante : abonnement, élèves facturés, SMS du mois, reste dû.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.AdminPlateforme)]
public sealed record ObtenirConsommationQuery : IQuery<Result<ConsommationDto>>;
