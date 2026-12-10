namespace VieScolaire.Contracts.V1;

/// <summary>Topic emploi-du-temps.</summary>
public sealed record EmploiDuTempsPublie(Guid EmploiDuTempsId, Guid ClasseId, int NombreCreneaux, DateTimeOffset PublieLe);
