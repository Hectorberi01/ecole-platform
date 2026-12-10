namespace BuildingBlocks.Application.Securite;

/// <summary>Requête de niveau plateforme : pas d'école dans le contexte (connexion, administration HBA).</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class SansEcoleAttribute : Attribute
{
}
