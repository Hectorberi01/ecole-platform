using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Commands.ExpirerPaiementsMobileMoney;

/// <summary>
/// Tâche quotidienne par école, après le rapprochement : un paiement Mobile Money initié avant cet instant et toujours
/// sans confirmation échoue (le parent peut payer à nouveau). Renvoie le nombre.
/// </summary>
[Autoriser(Systeme = true)]
public sealed record ExpirerPaiementsMobileMoneyCommand(DateTimeOffset InitiesAvant) : ICommand<Result<int>>;
