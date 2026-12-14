namespace Identite.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class IdentiteTypesEvenements
{
    public const int Version = 1;

    public const string EcoleCreee = "identite.ecole-creee";
    public const string ParametresEcoleModifies = "identite.parametres-ecole-modifies";
    public const string EcoleSuspendue = "identite.ecole-suspendue";
    public const string EcoleReactivee = "identite.ecole-reactivee";
    public const string UtilisateurCree = "identite.utilisateur-cree";
    public const string UtilisateurBloque = "identite.utilisateur-bloque";
    public const string UtilisateurDebloque = "identite.utilisateur-debloque";
    public const string RoleAttribue = "identite.role-attribue";
    public const string RoleRetire = "identite.role-retire";
    public const string SessionRevoquee = "identite.session-revoquee";
    public const string OtpDemande = "identite.otp-demande";
    public const string ReinitialisationMotDePasseDemandee = "identite.reinitialisation-mot-de-passe-demandee";
    public const string CompteTuteurLie = "identite.compte-tuteur-lie";
}
