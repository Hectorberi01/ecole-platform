using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Queries.SessionsExamen;

[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire)]
public sealed record SessionsExamenQuery : IQuery<Result<IReadOnlyList<SessionExamenDto>>>;
