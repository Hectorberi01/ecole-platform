using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application;

public static class VieScolaireErrors
{
    public static readonly Error EleveInconnu = Error.NotFound("eleve.inconnu", "Élève inconnu dans cette école.");
    public static readonly Error EmploiDuTempsIntrouvable = Error.NotFound("emploi-du-temps.introuvable", "Emploi du temps introuvable.");
    public static readonly Error SeanceIntrouvable = Error.NotFound("seance.introuvable", "Séance introuvable.");
    public static readonly Error AbsenceIntrouvable = Error.NotFound("absence.introuvable", "Absence introuvable.");
    public static readonly Error IncidentIntrouvable = Error.NotFound("incident.introuvable", "Incident introuvable.");
    public static readonly Error SanctionIntrouvable = Error.NotFound("sanction.introuvable", "Sanction introuvable.");
}
