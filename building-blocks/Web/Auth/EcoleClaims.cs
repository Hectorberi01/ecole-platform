namespace BuildingBlocks.Web.Auth;

public static class EcoleClaims
{
    public const string Subject = "sub";
    public const string Name = "name";
    public const string Role = "role";
    public const string TenantId = "tenant_id";

    /// <summary>Élève accessible dans l'école du jeton (un claim par enfant d'un parent, ou l'élève lui-même).</summary>
    public const string Eleve = "eleve";
}
