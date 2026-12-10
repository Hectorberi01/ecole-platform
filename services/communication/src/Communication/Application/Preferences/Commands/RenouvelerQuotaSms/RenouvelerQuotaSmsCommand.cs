using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Preferences.Commands.RenouvelerQuotaSms;

/// <summary>Tâche quotidienne par école : au premier passage du mois, le quota SMS inclus repart à son niveau. Renvoie true si renouvelé.</summary>
[Autoriser(Systeme = true)]
public sealed record RenouvelerQuotaSmsCommand(DateOnly Jour) : ICommand<Result<bool>>;
