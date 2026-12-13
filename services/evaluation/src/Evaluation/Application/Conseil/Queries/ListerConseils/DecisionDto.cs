namespace Evaluation.Application.Conseil.Queries.ListerConseils;

public sealed record DecisionDto(Guid EleveId, string Type, string? Commentaire);
