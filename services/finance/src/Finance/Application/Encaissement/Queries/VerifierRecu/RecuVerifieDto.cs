namespace Finance.Application.Encaissement.Queries.VerifierRecu;

public sealed record RecuVerifieDto(string Numero, string Ecole, long Montant, string Devise, DateTimeOffset EmisLe, bool Annule);
