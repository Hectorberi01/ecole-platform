using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Identite.Infrastructure.Persistence.Repositories;

internal sealed class DemandeReinitialisationRepository(IdentiteDbContext db) : IDemandeReinitialisationRepository
{
    public void Add(DemandeReinitialisation demande) => db.Set<DemandeReinitialisation>().Add(demande);

    public Task<DemandeReinitialisation?> GetAsync(DemandeReinitialisationId id, CancellationToken cancellationToken) =>
        db.Set<DemandeReinitialisation>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<int> CompterDepuisAsync(UtilisateurId utilisateur, DateTimeOffset depuis, CancellationToken cancellationToken) =>
        db.Set<DemandeReinitialisation>().CountAsync(d => d.Utilisateur == utilisateur && d.DemandeeLe >= depuis, cancellationToken);
}
