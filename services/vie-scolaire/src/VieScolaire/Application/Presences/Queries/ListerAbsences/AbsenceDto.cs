namespace VieScolaire.Application.Presences.Queries.ListerAbsences;

public sealed record AbsenceDto(Guid Id, Guid EleveId, Guid ClasseId, Guid SeanceId, DateOnly Date, TimeOnly? Debut, TimeOnly? Fin, string Statut, string? JustificatifMotif, string? MotifRefus);
