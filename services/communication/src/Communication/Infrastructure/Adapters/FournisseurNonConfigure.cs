using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Infrastructure.Adapters;

internal sealed class FournisseurNonConfigure(Canal canal) : IFournisseurCanal
{
    public Canal Canal => canal;

    public Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken) =>
        Task.FromResult(new EnvoiFournisseur(false, $"Aucun fournisseur {canal} configuré."));
}
