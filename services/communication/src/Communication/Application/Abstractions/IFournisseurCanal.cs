using Communication.Domain.Notifications;

namespace Communication.Application.Abstractions;

/// <summary>Envoi par un canal ; une erreur du fournisseur est rendue, jamais levée.</summary>
public interface IFournisseurCanal
{
    Canal Canal { get; }

    /// <summary>cleIdempotence : identique pour un même essai rejoué (notification et canal), transmise au fournisseur qui la gère.</summary>
    Task<EnvoiFournisseur> EnvoyerAsync(Destinataire destinataire, string contenu, string cleIdempotence, CancellationToken cancellationToken);
}
