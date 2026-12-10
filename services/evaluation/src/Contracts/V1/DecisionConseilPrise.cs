namespace Evaluation.Contracts.V1;

/// <summary>Topic conseil-de-classe : Type = Felicitations, Encouragements, TableauDHonneur, Avertissement, Blame, Passage, Redoublement ou Exclusion.</summary>
public sealed record DecisionConseilPrise(Guid ConseilId, Guid EleveId, string Type, DateTimeOffset PriseLe);
