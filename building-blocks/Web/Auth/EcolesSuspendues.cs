namespace BuildingBlocks.Web.Auth;

/// <summary>Écoles suspendues : ensemble Redis tenu par Identité, lu par la gateway pour refuser leurs requêtes.</summary>
public static class EcolesSuspendues
{
    public const string CleRedis = "ecoles:suspendues";

    public const string CodeErreur = "ecole.suspendue";
}
