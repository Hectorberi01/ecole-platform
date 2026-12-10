using Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;

namespace Evaluation.Api.Endpoints;

public sealed record DecisionsRequete(DateOnly Date, bool FinDAnnee, IReadOnlyList<DecisionSaisie> Decisions);
