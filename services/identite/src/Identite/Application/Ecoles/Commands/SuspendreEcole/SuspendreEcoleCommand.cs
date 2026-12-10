using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Commands.SuspendreEcole;

/// <summary>
/// Interne (Plateforme : école suspendue ou résiliée) : plus aucun jeton n'est émis pour l'école, et la gateway refuse
/// ses requêtes. Idempotente.
/// </summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record SuspendreEcoleCommand(Guid EcoleId, string Motif) : ICommand<Result>;
