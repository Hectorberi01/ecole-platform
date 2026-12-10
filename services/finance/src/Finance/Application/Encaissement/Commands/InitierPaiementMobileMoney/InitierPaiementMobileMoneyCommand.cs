using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Echanges;

namespace Finance.Application.Encaissement.Commands.InitierPaiementMobileMoney;

/// <summary>Demande de paiement envoyée au téléphone du payeur ; la confirmation arrive par webhook. Renvoie l'identifiant du paiement.</summary>
[Autoriser(Roles.Parent)]
public sealed record InitierPaiementMobileMoneyCommand(Guid EcheancierId, long Montant, OperateurDto Operateur, string NumeroPayeur) : ICommand<Result<Guid>>;
