using System.Security.Cryptography;
using System.Text;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Tests.Application.Fakes;

/// <summary>Code OTP fixe, jetons numérotés, vraie empreinte SHA-256.</summary>
public sealed class HacheurDeTest : IHacheurSecret
{
    public const string CodeOtp = "123456";

    private int _jetons;

    public string GenererCodeOtp() => CodeOtp;

    public string GenererJeton() => $"jeton-{++_jetons}";

    public string Empreinte(string secret) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

    public string HacherMotDePasse(string motDePasse) => "hache:" + motDePasse.PadRight(40, '.');

    public bool VerifierMotDePasse(string motDePasse, MotDePasseHache hache) => hache.Valeur == HacherMotDePasse(motDePasse);
}
