using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Microsoft.EntityFrameworkCore;

namespace Identite.Infrastructure.Persistence.Repositories;

internal sealed class UtilisateurRepository(IdentiteDbContext db) : IUtilisateurRepository
{
    public void Add(Utilisateur utilisateur) => db.Set<Utilisateur>().Add(utilisateur);

    public Task<Utilisateur?> GetAsync(UtilisateurId id, CancellationToken cancellationToken) =>
        db.Set<Utilisateur>().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<Utilisateur?> ParTelephoneAsync(Telephone telephone, CancellationToken cancellationToken) =>
        db.Set<Utilisateur>().SingleOrDefaultAsync(u => u.Telephone == telephone, cancellationToken);

    public Task<Utilisateur?> ParEmailAsync(Email email, CancellationToken cancellationToken) =>
        db.Set<Utilisateur>().SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<IReadOnlyList<Utilisateur>> TuteursDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken) =>
        await db.Set<Utilisateur>().Where(u => u.Enfants.Any(e => e.Ecole == ecole && e.Eleve == eleve)).ToListAsync(cancellationToken);
}
