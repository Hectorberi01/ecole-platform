using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Commands.ReactiverEcole;

/// <summary>Interne (Plateforme : école réactivée après paiement) : l'école retrouve ses accès. Idempotente.</summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record ReactiverEcoleCommand(Guid EcoleId) : ICommand<Result>;
