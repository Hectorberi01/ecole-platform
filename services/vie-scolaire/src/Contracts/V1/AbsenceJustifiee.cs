namespace VieScolaire.Contracts.V1;

/// <summary>Topic absence : le motif reste dans Vie scolaire. Classe et date de l'absence (absentes des anciens messages) : statistiques de Reporting.</summary>
public sealed record AbsenceJustifiee(Guid AbsenceId, Guid EleveId, DateTimeOffset JustifieeLe, Guid? ClasseId = null, DateOnly? Date = null);
