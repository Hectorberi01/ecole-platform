using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Abonnements.Queries.ListerOffres;

/// <summary>Catalogue des offres, proposées ou retirées.</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record ListerOffresQuery : IQuery<Result<IReadOnlyList<OffreDto>>>;
