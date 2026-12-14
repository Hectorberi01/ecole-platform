namespace Finance.Application.Recouvrement.Queries.HistoriqueRelances;

public sealed record ActionRelanceDto(Guid DossierId, DateTimeOffset Le, string Type, string Palier, string? Resultat, string? Note, DateOnly? Promesse, bool DossierClos);
