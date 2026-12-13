using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Mobilite.Queries.ObtenirTransfert;

namespace Scolarite.Application.Mobilite.Queries.TransfertsEleve;

/// <summary>Départs d'un élève par transfert, pour sa famille (parent : ses enfants seulement).</summary>
[Autoriser(Roles.Parent, Roles.ParentHistorique)]
public sealed record TransfertsEleveQuery(Guid EleveId) : IQuery<Result<IReadOnlyList<TransfertDto>>>, IConcerneEleve;
