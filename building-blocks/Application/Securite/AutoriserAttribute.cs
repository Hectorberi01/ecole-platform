namespace BuildingBlocks.Application.Securite;

/// <summary>Rôles autorisés à envoyer la requête (aucun rôle = tout utilisateur connecté). Systeme = aussi permise sans utilisateur (handler d'intégration, tâche planifiée).</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class AutoriserAttribute(params string[] roles) : Attribute
{
    public IReadOnlyCollection<string> Roles { get; } = roles;

    public bool Systeme { get; init; }
}
