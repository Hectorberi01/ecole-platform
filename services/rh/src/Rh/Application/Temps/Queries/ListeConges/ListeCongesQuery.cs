using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Queries.ListeConges;

/// <summary>Demandes de congé de l'école, des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Directeur, Roles.Fondateur)]
public sealed record ListeCongesQuery : IQuery<Result<IReadOnlyList<CongeDto>>>;
