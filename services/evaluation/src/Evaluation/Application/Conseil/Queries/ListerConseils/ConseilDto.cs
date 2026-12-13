namespace Evaluation.Application.Conseil.Queries.ListerConseils;

public sealed record ConseilDto(Guid Id, Guid ClasseId, Guid PeriodeId, DateOnly Date, bool FinDAnnee, string Statut, IReadOnlyList<DecisionDto> Decisions);
