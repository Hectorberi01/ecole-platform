using BuildingBlocks.Domain.Results;

namespace Administratif.Application;

public static class AdministratifErrors
{
    public static readonly Error DemandeIntrouvable = Error.NotFound("demande-document.introuvable", "Demande introuvable.");
    public static readonly Error DocumentIntrouvable = Error.NotFound("document.introuvable", "Document introuvable.");
    public static readonly Error EleveInconnu = Error.NotFound("document.eleve-inconnu", "Élève inconnu.");
    public static readonly Error CarteIntrouvable = Error.NotFound("carte.introuvable", "Aucune carte émise pour cet élève cette année.");

    public static readonly Error SessionIntrouvable = Error.NotFound("examen.session-introuvable", "Session d'examen introuvable.");
    public static readonly Error CandidatureIntrouvable = Error.NotFound("examen.candidature-introuvable", "Candidature introuvable.");
}
