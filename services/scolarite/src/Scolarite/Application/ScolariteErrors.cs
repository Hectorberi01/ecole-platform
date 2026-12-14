using BuildingBlocks.Domain.Results;

namespace Scolarite.Application;

public static class ScolariteErrors
{
    public static readonly Error AnneeIntrouvable = Error.NotFound("annee-scolaire.introuvable", "Année scolaire introuvable.");
    public static readonly Error ClasseIntrouvable = Error.NotFound("classe.introuvable", "Classe introuvable.");
    public static readonly Error EleveIntrouvable = Error.NotFound("eleve.introuvable", "Élève introuvable.");
    public static readonly Error PhotoIntrouvable = Error.NotFound("eleve.photo-introuvable", "Pas de photo pour cet élève.");
    public static readonly Error InscriptionIntrouvable = Error.NotFound("inscription.introuvable", "Inscription introuvable.");
    public static readonly Error TransfertIntrouvable = Error.NotFound("transfert.introuvable", "Demande de transfert introuvable.");
    public static readonly Error EcoleInconnue = Error.NotFound("transfert.ecole-inconnue", "École d'accueil inconnue.");
    public static readonly Error ImportIntrouvable = Error.NotFound("import.introuvable", "Import introuvable.");

    public static readonly Error CodeConsentementInvalide = Error.Validation("transfert.code-invalide", "Code de confirmation invalide ou expiré.");

    public static readonly Error FichierIntrouvable = Error.NotFound("import.fichier-introuvable", "Fichier d'import introuvable.");
    public static readonly Error TuteurIntrouvable = Error.NotFound("tuteur.introuvable", "Tuteur introuvable.");
    public static readonly Error PasTuteur = Error.Forbidden("eleve.pas-tuteur", "Vous n'êtes pas tuteur de cet élève.");
}
