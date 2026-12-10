using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Commands.RapprocherMobileMoney;

/// <summary>Relevé de l'opérateur du jour : les paiements restés en attente (webhook perdu) sont confirmés ; les inconnus sont listés.</summary>
[Autoriser(Roles.Comptable, Systeme = true)]
public sealed record RapprocherMobileMoneyCommand(DateOnly Jour) : ICommand<Result<Rapprochement>>;
