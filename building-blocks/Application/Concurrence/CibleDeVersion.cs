namespace BuildingBlocks.Application.Concurrence;

/// <summary>Règles If-Match partagées par la persistance et les doublures de test.</summary>
public static class CibleDeVersion
{
    /// <summary>Agrégat visé par If-Match parmi les modifiés : celui de la ressource {id}, sinon l'unique modifié.</summary>
    public static T? Choisir<T>(VersionAttendue attendue, IReadOnlyCollection<T> modifies, Func<T, object> agregat)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(attendue);
        ArgumentNullException.ThrowIfNull(modifies);
        ArgumentNullException.ThrowIfNull(agregat);
        if (attendue.Ressource is { } ressource && modifies.FirstOrDefault(m => Identifiant(agregat(m)) == ressource) is { } parId)
        {
            return parId;
        }

        return modifies.Count == 1 ? modifies.First() : null;
    }

    /// <summary>Lève ConflitDeVersionException si la version lue diffère de celle attendue.</summary>
    public static void Verifier(VersionAttendue attendue, ulong? version)
    {
        ArgumentNullException.ThrowIfNull(attendue);
        if (attendue.Attendue is { } exigee && version is { } lue && lue != exigee)
        {
            throw new ConflitDeVersionException($"La ressource est en version {lue}, la requête attendait {exigee}.");
        }
    }

    /// <summary>Au chargement : l'agrégat de la ressource {id} doit être à la version attendue (409 avant toute règle métier).</summary>
    public static void VerifierAuChargement(VersionAttendue attendue, object agregat, ulong version)
    {
        ArgumentNullException.ThrowIfNull(attendue);
        if (attendue is { Ressource: { } ressource, Attendue: not null } && Identifiant(agregat) == ressource)
        {
            Verifier(attendue, version);
        }
    }

    /// <summary>Identifiant Guid d'un agrégat (Id Guid ou identifiant typé avec une propriété Value).</summary>
    public static Guid? Identifiant(object agregat)
    {
        ArgumentNullException.ThrowIfNull(agregat);
        var id = agregat.GetType().GetProperty("Id")?.GetValue(agregat);
        return id switch
        {
            Guid g => g,
            null => null,
            _ => id.GetType().GetProperty("Value")?.GetValue(id) as Guid?,
        };
    }
}
