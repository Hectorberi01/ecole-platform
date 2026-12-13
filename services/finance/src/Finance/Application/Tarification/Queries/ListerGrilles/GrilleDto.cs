namespace Finance.Application.Tarification.Queries.ListerGrilles;

public sealed record GrilleDto(Guid Id, Guid AnneeScolaireId, string Niveau, bool Publiee, IReadOnlyList<LigneGrilleDto> Frais, IReadOnlyList<ReductionGrilleDto> Reductions);
