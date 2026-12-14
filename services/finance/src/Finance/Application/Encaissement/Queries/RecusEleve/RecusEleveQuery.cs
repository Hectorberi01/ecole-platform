using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Encaissement.Queries.ListerRecus;

namespace Finance.Application.Encaissement.Queries.RecusEleve;

/// <summary>Reçus d'un élève pour sa famille (parent : ses enfants seulement), des plus récents aux plus anciens.</summary>
[Autoriser(Roles.Parent, Roles.ParentHistorique)]
public sealed record RecusEleveQuery(Guid EleveId) : IQuery<Result<IReadOnlyList<RecuDto>>>, IConcerneEleve;
