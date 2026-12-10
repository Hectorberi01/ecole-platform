using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Queries.GetCompteEleve;

[Autoriser(Roles.Caissier, Roles.Comptable, Roles.Directeur, Roles.Fondateur)]
public sealed record GetCompteEleveQuery(Guid EleveId) : IQuery<Result<CompteEleveDto>>;
