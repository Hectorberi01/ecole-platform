using Communication.Application.Abstractions;
using Communication.Domain.Notifications;

namespace Communication.Tests.Application.Fakes;

/// <summary>Garde les envois ; un canal marqué en panne échoue.</summary>
public sealed class FournisseurDeTest(Canal canal) : IFournisseurCanal
{
    public Canal Canal { get; } = canal;

    public bool EnPanne { get; set; }

    public List<(Destinataire Destinataire, string Contenu)> Envois { get; } = [];

    public Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken)
    {
        if (EnPanne)
        {
            return Task.FromResult(new EnvoiFournisseur(false, "Indisponible"));
        }

        Envois.Add((destinataire, contenu));
        return Task.FromResult(EnvoiFournisseur.Ok);
    }
}
