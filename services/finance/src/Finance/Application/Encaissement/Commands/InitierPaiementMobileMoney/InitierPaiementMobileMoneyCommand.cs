using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Echanges;

namespace Finance.Application.Encaissement.Commands.InitierPaiementMobileMoney;

/// <summary>Demande de paiement envoyée au téléphone du payeur, par le parent ou au guichet (caisse ouverte) ; la confirmation arrive par webhook. Renvoie l'identifiant du paiement.</summary>
[Autoriser(Roles.Parent, Roles.Caissier)]
public sealed record InitierPaiementMobileMoneyCommand(Guid EcheancierId, long Montant, OperateurDto Operateur, string NumeroPayeur) : ICommand<Result<Guid>>;
