using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Queries.ObtenirPaiement;

/// <summary>Suivi d'un paiement Mobile Money par le parent jusqu'à la confirmation de l'opérateur.</summary>
[Autoriser(Roles.Parent)]
public sealed record ObtenirPaiementQuery(Guid PaiementId) : IQuery<Result<PaiementDto>>;
