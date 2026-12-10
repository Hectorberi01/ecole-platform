using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Domain.Personnel;

namespace Rh.Infrastructure.Persistence.Repositories;

internal sealed class EmployeRepository(RhDbContext db) : IEmployeRepository
{
    public void Add(Employe employe) => db.Set<Employe>().Add(employe);

    public Task<Employe?> GetAsync(EmployeId id, CancellationToken cancellationToken) => db.Set<Employe>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<Employe?> DuCompteAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        db.Set<Employe>().SingleOrDefaultAsync(e => e.Utilisateur == utilisateur, cancellationToken);

    public async Task<IReadOnlyList<Employe>> ActifsAsync(CancellationToken cancellationToken) =>
        await db.Set<Employe>().Where(e => e.Statut == StatutEmploye.Actif).ToListAsync(cancellationToken);
}
