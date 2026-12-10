using Administratif.Application.Abstractions;

namespace Administratif.Infrastructure.Adapters;

/// <summary>Lien public de vérification : Administratif:UrlPublique (adresse de la passerelle) + chemin de l'endpoint.</summary>
internal sealed class SignatureQr(IConfiguration configuration) : ISignatureQr
{
    public string LienVerification(string jeton)
    {
        var base_ = configuration["Administratif:UrlPublique"] ?? throw new InvalidOperationException("Administratif:UrlPublique n'est pas configurée.");
        return $"{base_.TrimEnd('/')}/api/administratif/v1/documents/verification/{Uri.EscapeDataString(jeton)}";
    }
}
