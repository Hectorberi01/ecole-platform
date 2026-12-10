using BuildingBlocks.Adapters.Redis;
using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Infrastructure.Adapters;

/// <summary>Débit par fournisseur partagé entre les instances (Redis) : on attend un créneau jusqu'à 5 s, puis le canal échoue.</summary>
internal sealed class FournisseurLimite(IFournisseurCanal fournisseur, ILimiteurDebit limiteur, int parSeconde) : IFournisseurCanal
{
    private static readonly TimeSpan AttenteMaximum = TimeSpan.FromSeconds(5);

    public Canal Canal => fournisseur.Canal;

    public async Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        var limite = DateTimeOffset.UtcNow + AttenteMaximum;
        while (!await limiteur.AutoriserAsync($"envois:{Canal}:{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}", parSeconde, TimeSpan.FromSeconds(2)))
        {
            if (DateTimeOffset.UtcNow > limite)
            {
                return new EnvoiFournisseur(false, "Débit du fournisseur dépassé.");
            }

            await Task.Delay(200, cancellationToken);
        }

        return await fournisseur.EnvoyerAsync(destinataire, contenu, cleIdempotence, cancellationToken);
    }
}
