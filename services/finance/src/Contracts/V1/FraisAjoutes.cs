namespace Finance.Contracts.V1;

/// <summary>Topic echeancier : frais facturés en cours d'année, ajoutés aux impayés attendus (Reporting).</summary>
public sealed record FraisAjoutes(Guid EcheancierId, Guid EleveId, long Montant, string Devise, int NombreEcheances, DateTimeOffset AjoutesLe);
