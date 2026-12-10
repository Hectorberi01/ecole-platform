using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Commands.DetecterFacturesSaasEnRetard;

/// <summary>Tâche quotidienne : chaque facture émise dont l'échéance est passée passe en retard. Renvoie le nombre.</summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record DetecterFacturesSaasEnRetardCommand(DateOnly Date) : ICommand<Result<int>>;
