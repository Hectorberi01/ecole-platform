namespace Finance.Contracts.V1;

/// <summary>Topic echeancier : sert au calcul des impayés attendus (Reporting).</summary>
public sealed record EcheancierCree(Guid EcheancierId, Guid EleveId, Guid AnneeScolaireId, long Total, string Devise, int NombreEcheances, DateTimeOffset CreeLe);
