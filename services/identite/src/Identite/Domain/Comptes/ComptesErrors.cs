using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Comptes;

public static class ComptesErrors
{
    public static readonly Error TelephoneInvalide = Error.Validation("utilisateur.telephone-invalide", "Le numéro de téléphone est invalide.");

    public static readonly Error EmailInvalide = Error.Validation("utilisateur.email-invalide", "L'adresse e-mail est invalide.");

    public static readonly Error NomInvalide =
        Error.Validation("utilisateur.nom-invalide", $"Le nom affiché fait de 2 à {NomAffiche.LongueurMaximale} caractères.");

    public static readonly Error MotDePasseHacheInvalide = Error.Validation("utilisateur.mot-de-passe-hache-invalide", "Le hachage du mot de passe est invalide.");

    public static readonly Error PasDeMotDePasse =
        Error.Conflict("utilisateur.pas-de-mot-de-passe", "Ce compte se connecte par OTP : il n'a pas de mot de passe.");

    public static readonly Error EnfantNonSuivi = Error.NotFound("utilisateur.enfant-non-suivi", "Cet élève n'est pas suivi par cet utilisateur.");

    public static readonly Error CompteNonEleve =
        Error.Conflict("utilisateur.compte-non-eleve", "Ce téléphone appartient déjà à un parent ou à un membre du personnel.");

    public static readonly Error AutreEleveDansLEcole =
        Error.Conflict("utilisateur.autre-eleve", "Ce compte est déjà celui d'un autre élève de l'école.");

    public static readonly Error MotifObligatoire = Error.Validation("utilisateur.motif-obligatoire", "Le motif de blocage est obligatoire.");

    public static Error TransitionInterdite(StatutUtilisateur depuis, StatutUtilisateur vers) =>
        Error.Conflict("utilisateur.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
