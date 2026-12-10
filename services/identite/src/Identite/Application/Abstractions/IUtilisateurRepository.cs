using BuildingBlocks.Domain;
using Identite.Domain.Comptes;

namespace Identite.Application.Abstractions;

public interface IUtilisateurRepository
{
    void Add(Utilisateur utilisateur);

    Task<Utilisateur?> GetAsync(UtilisateurId id, CancellationToken cancellationToken);

    Task<Utilisateur?> ParTelephoneAsync(Telephone telephone, CancellationToken cancellationToken);

    Task<Utilisateur?> ParEmailAsync(Email email, CancellationToken cancellationToken);

    /// <summary>Utilisateurs qui suivent cet élève de l'école.</summary>
    Task<IReadOnlyList<Utilisateur>> TuteursDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken);
}
