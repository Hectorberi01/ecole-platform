using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Echanges;

namespace Finance.Application.Facturation.Commands.AccorderReduction;

/// <summary>Réduction décidée en cours d'année (montant en XOF, motif) : l'échéancier est recalculé.</summary>
[Autoriser(Roles.Directeur)]
public sealed record AccorderReductionCommand(Guid EcheancierId, TypeFraisDto Type, long Montant, string Motif) : ICommand<Result>;
