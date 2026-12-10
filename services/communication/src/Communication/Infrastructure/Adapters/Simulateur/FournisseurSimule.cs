using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Infrastructure.Adapters.Simulateur;

/// <summary>Développement : rien ne part, le message est journalisé (codes OTP lisibles dans les logs locaux).</summary>
internal sealed class FournisseurSimule(Canal canal, ILogger<FournisseurSimule> logger) : IFournisseurCanal
{
    public Canal Canal => canal;

    public Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destinataire);
        logger.LogInformation("[simulé] {Canal} vers {Utilisateur} ({Telephone}{Email}) : {Contenu}", canal, destinataire.Utilisateur, destinataire.Telephone, destinataire.Email, contenu);
        return Task.FromResult(EnvoiFournisseur.Ok);
    }
}
