namespace VieScolaire.Application.Presences.Queries.AbsentsDuJour;

public sealed record AbsentDto(Guid AbsenceId, Guid EleveId, Guid ClasseId, string Matiere, TimeOnly Debut, string Statut);
