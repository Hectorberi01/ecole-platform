using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Application.Abstractions;

public interface IDemandeOtpRepository
{
    void Add(DemandeOtp demande);

    Task<DemandeOtp?> GetAsync(DemandeOtpId id, CancellationToken cancellationToken);

    /// <summary>Demandes du numéro depuis cet instant (fenêtre anti-abus).</summary>
    Task<int> CompterDepuisAsync(Telephone telephone, DateTimeOffset depuis, CancellationToken cancellationToken);

    /// <summary>Demande la plus récente du numéro (confirmation d'une opération par code).</summary>
    Task<DemandeOtp?> DerniereAsync(Telephone telephone, CancellationToken cancellationToken);
}
