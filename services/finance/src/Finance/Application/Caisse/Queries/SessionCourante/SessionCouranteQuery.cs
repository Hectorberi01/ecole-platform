using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Caisse.Queries.SessionCourante;

/// <summary>Session ouverte du caissier connecté ; introuvable s'il n'en a pas.</summary>
[Autoriser(Roles.Caissier)]
public sealed record SessionCouranteQuery : IQuery<Result<SessionCaisseDto>>;
