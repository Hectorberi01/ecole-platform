using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

/// <summary>Échéances, payé et reste dû de l'élève (montants en XOF).</summary>
[Autoriser(Roles.Parent, Roles.Caissier)]
public sealed record ObtenirSoldeEleveQuery(Guid EleveId) : IQuery<Result<SoldeEleveDto>>, IConcerneEleve;
