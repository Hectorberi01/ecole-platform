namespace Evaluation.Application.Bulletins.Queries.AppreciationsClasse;

public sealed record AppreciationsEleveDto(Guid EleveId, string? Generale, IReadOnlyDictionary<string, string> Matieres);
