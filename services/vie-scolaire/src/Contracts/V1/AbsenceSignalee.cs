namespace VieScolaire.Contracts.V1;

/// <summary>Topic absence : Communication prévient le parent le jour même (VS-03).</summary>
public sealed record AbsenceSignalee(Guid AbsenceId, Guid EleveId, Guid ClasseId, Guid SeanceId, DateOnly Date);
