namespace Finance.Contracts.V1;

/// <summary>Topic echeancier : départ de l'élève, solde dû conservé.</summary>
public sealed record EcheancesAnnulees(Guid EcheancierId, Guid EleveId, int Nombre, long MontantAnnule, string Devise, DateTimeOffset AnnuleesLe);
