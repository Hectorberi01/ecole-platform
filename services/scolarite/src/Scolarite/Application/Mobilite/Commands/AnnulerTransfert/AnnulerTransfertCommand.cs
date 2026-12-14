using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.AnnulerTransfert;

/// <summary>Le parent refuse (avant son consentement) ou annule le transfert, tant que l'élève n'est pas libéré.</summary>
[Autoriser(Roles.Parent)]
public sealed record AnnulerTransfertCommand(Guid DemandeTransfertId, string Motif) : ICommand<Result>;
