using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Queries.ListeCandidats;

[Autoriser(Roles.Directeur, Roles.Secretaire)]
public sealed record ListeCandidatsQuery(Guid SessionId) : IQuery<Result<IReadOnlyList<CandidatDto>>>;
