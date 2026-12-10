using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Domain.Contrats;
using Rh.Domain.Personnel;

namespace Rh.Infrastructure.Persistence.Repositories;

internal sealed class ContratRepository(RhDbContext db) : IContratRepository
{
    public void Add(Contrat contrat) => db.Set<Contrat>().Add(contrat);

    public Task<Contrat?> GetAsync(ContratId id, CancellationToken cancellationToken) => db.Set<Contrat>().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Contrat?> EnCoursAsync(EmployeId employe, CancellationToken cancellationToken) =>
        db.Set<Contrat>().SingleOrDefaultAsync(c => c.Employe == employe && c.Statut == StatutContrat.EnCours, cancellationToken);
}
