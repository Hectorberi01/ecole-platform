using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Queries.ObtenirTransfert;

/// <summary>Suivi d'un transfert : lu par l'école d'origine, l'école d'accueil et le tuteur de l'élève.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire, Roles.Parent)]
public sealed record ObtenirTransfertQuery(Guid DemandeTransfertId) : IQuery<Result<TransfertDto>>;
