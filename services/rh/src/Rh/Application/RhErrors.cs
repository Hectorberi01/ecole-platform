using BuildingBlocks.Domain.Results;

namespace Rh.Application;

public static class RhErrors
{
    public static readonly Error EmployeIntrouvable = Error.NotFound("employe.introuvable", "Employé introuvable.");
    public static readonly Error ContratIntrouvable = Error.NotFound("contrat.introuvable", "Contrat introuvable.");
    public static readonly Error AffectationIntrouvable = Error.NotFound("affectation.introuvable", "Affectation introuvable.");
    public static readonly Error FeuilleIntrouvable = Error.NotFound("feuille-heures.introuvable", "Feuille d'heures introuvable.");
    public static readonly Error PaieIntrouvable = Error.NotFound("paie.introuvable", "Paie du mois introuvable.");
    public static readonly Error CongeIntrouvable = Error.NotFound("conge.introuvable", "Congé introuvable.");
    public static readonly Error PasDeCompte = Error.Forbidden("employe.pas-de-compte", "Votre compte n'est lié à aucun employé.");
    public static readonly Error BulletinIntrouvable = Error.NotFound("bulletin-paie.introuvable", "Bulletin de paie introuvable.");
}
