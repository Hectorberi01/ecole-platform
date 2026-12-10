namespace Finance.Application.Caisse.Queries.JournalDeCaisse;

/// <summary>Montants en XOF ; Ecart nul tant que la session est ouverte.</summary>
public sealed record JournalCaisseDto(Guid SessionId, string Poste, string Statut, long FondInitial, long Encaisse, long? Compte, long? Ecart, IReadOnlyList<LigneJournalDto> Lignes);
