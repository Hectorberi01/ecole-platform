using Communication.Application.Abstractions;
using Communication.Domain.Annonces;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class RendezVousRepository(CommunicationDbContext db) : IRendezVousRepository
{
    public void Add(RendezVous rendezVous) => db.Set<RendezVous>().Add(rendezVous);

    public Task<RendezVous?> GetAsync(RendezVousId id, CancellationToken cancellationToken) =>
        db.Set<RendezVous>().SingleOrDefaultAsync(r => r.Id == id, cancellationToken);
}
