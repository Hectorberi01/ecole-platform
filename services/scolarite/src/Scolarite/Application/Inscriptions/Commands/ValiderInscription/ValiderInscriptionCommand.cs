using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Inscriptions.Commands.ValiderInscription;

/// <summary>Frais d'inscription payés (FraisInscriptionPayes) ou dispense décidée par la direction. Idempotente.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Systeme = true)]
public sealed record ValiderInscriptionCommand(Guid InscriptionId) : ICommand<Result>;
