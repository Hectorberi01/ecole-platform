namespace Finance.Api.Endpoints;

/// <summary>Montant en XOF ; SaisieLe : heure de la saisie sur l'appareil.</summary>
public sealed record EspecesRequete(DateTimeOffset SaisieLe, Guid EcheancierId, long Montant);
