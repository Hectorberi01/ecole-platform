using Evaluation.Application.Echanges;

namespace Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;

public sealed record DecisionSaisie(Guid EleveId, TypeDecisionDto Type, string? Commentaire = null);
