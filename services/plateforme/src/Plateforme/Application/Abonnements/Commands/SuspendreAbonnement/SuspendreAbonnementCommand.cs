using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Abonnements.Commands.SuspendreAbonnement;

/// <summary>Impayé : l'abonnement et l'école sont suspendus (connexions bloquées).</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record SuspendreAbonnementCommand(Guid EcoleId, string Motif) : ICommand<Result>;
