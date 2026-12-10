namespace Administratif.Application.Abstractions;

/// <summary>Lien de vérification encodé dans le QR imprimé.</summary>
public interface ISignatureQr
{
    /// <summary>URL publique du QR : .../api/administratif/v1/documents/verification/{jeton}.</summary>
    string LienVerification(string jeton);
}
