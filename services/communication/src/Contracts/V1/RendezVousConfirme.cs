namespace Communication.Contracts.V1;

/// <summary>Topic rendez-vous.</summary>
public sealed record RendezVousConfirme(Guid RendezVousId, Guid DemandeurId, Guid InterlocuteurId, DateTimeOffset Debut, DateTimeOffset ConfirmeLe);
