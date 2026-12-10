namespace Finance.Application.Caisse.Queries.JournalDeCaisse;

public sealed record LigneJournalDto(string NumeroRecu, long Montant, bool Annule);
