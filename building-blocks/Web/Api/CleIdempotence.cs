using System.Reflection;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web.Api;

/// <summary>En-tête Idempotency-Key (UUID) obligatoire sur les commandes rejouées hors ligne.</summary>
public sealed record CleIdempotence(Guid Valeur)
{
    public const string EnTete = "Idempotency-Key";

    public static ValueTask<CleIdempotence?> BindAsync(HttpContext context, ParameterInfo parameter)
    {
        ArgumentNullException.ThrowIfNull(context);
        var valeur = context.Request.Headers[EnTete].ToString();
        if (!Guid.TryParse(valeur, out var cle) || cle == Guid.Empty)
        {
            throw new RequeteInvalideException("idempotence.cle-requise", $"L'en-tête {EnTete} (UUID) est obligatoire pour cette commande.");
        }

        return ValueTask.FromResult<CleIdempotence?>(new CleIdempotence(cle));
    }
}
