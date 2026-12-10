using Identite.Domain.Comptes;

namespace Identite.Application.Abstractions;

/// <summary>Génère et hache les secrets : codes OTP, jetons de rafraîchissement, mots de passe.</summary>
public interface IHacheurSecret
{
    /// <summary>Code OTP à 6 chiffres.</summary>
    string GenererCodeOtp();

    /// <summary>Jeton de rafraîchissement aléatoire (au moins 256 bits).</summary>
    string GenererJeton();

    /// <summary>SHA-256 en hexadécimal : empreinte stockée d'un code OTP ou d'un jeton.</summary>
    string Empreinte(string secret);

    string HacherMotDePasse(string motDePasse);

    bool VerifierMotDePasse(string motDePasse, MotDePasseHache hache);
}
