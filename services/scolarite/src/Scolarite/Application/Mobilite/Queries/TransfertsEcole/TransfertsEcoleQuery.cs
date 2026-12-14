using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Queries.TransfertsEcole;

/// <summary>Départs et arrivées par transfert de l'école courante, des plus récents aux plus anciens.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record TransfertsEcoleQuery : IQuery<Result<IReadOnlyList<TransfertEcoleDto>>>;
