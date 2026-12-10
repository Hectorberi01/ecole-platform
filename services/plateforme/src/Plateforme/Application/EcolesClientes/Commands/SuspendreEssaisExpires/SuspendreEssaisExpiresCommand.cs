using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.EcolesClientes.Commands.SuspendreEssaisExpires;

/// <summary>Tâche quotidienne : les écoles dont l'essai est terminé sans activation sont suspendues. Renvoie le nombre.</summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record SuspendreEssaisExpiresCommand(DateOnly Date) : ICommand<Result<int>>;
