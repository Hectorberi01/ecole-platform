namespace Identite.Domain.Comptes;

/// <summary>ID-02 : téléphone + OTP SMS pour les parents et élèves, e-mail + mot de passe pour le personnel.</summary>
public enum ModeConnexion
{
    TelephoneOtp,
    EmailMotDePasse,
}
