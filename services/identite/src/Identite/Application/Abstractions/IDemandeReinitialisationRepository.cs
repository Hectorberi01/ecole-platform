using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Application.Abstractions;

public interface IDemandeReinitialisationRepository
{
    void Add(DemandeReinitialisation demande);

    Task<DemandeReinitialisation?> GetAsync(DemandeReinitialisationId id, CancellationToken cancellationToken);

    /// <summary>Demandes du compte depuis cet instant (fenêtre anti-abus).</summary>
    Task<int> CompterDepuisAsync(UtilisateurId utilisateur, DateTimeOffset depuis, CancellationToken cancellationToken);
}
