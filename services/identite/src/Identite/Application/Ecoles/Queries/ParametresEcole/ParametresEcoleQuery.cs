using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Queries.ParametresEcole;

/// <summary>Nom et paramètres de l'école courante.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ParametresEcoleQuery : IQuery<Result<ParametresEcoleDto>>;
