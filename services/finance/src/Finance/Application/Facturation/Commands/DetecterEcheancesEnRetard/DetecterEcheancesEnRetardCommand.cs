using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Facturation.Commands.DetecterEcheancesEnRetard;

/// <summary>Tâche quotidienne par école : chaque échéance dépassée passe en retard (relance du parent). Renvoie le nombre.</summary>
[Autoriser(Systeme = true)]
public sealed record DetecterEcheancesEnRetardCommand : ICommand<Result<int>>;
