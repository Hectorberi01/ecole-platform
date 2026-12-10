using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;

/// <summary>Conseil de la classe pour la période (planifié au besoin) et décisions par élève.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record EnregistrerDecisionsConseilCommand(Guid ClasseId, Guid PeriodeId, DateOnly Date, bool FinDAnnee, IReadOnlyList<DecisionSaisie> Decisions)
    : ICommand<Result<Guid>>;
