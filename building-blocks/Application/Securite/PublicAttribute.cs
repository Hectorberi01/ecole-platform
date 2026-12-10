namespace BuildingBlocks.Application.Securite;

/// <summary>Requête ouverte à tous, sans authentification (OTP, vérification d'un reçu par QR, webhook signé).</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PublicAttribute : Attribute
{
}
