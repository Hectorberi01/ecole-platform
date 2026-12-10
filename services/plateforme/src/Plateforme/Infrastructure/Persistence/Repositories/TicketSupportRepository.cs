using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class TicketSupportRepository(PlateformeDbContext db) : ITicketSupportRepository
{
    public void Add(TicketSupport ticket) => db.Set<TicketSupport>().Add(ticket);

    public Task<TicketSupport?> GetAsync(TicketSupportId id, CancellationToken cancellationToken) =>
        db.Set<TicketSupport>().SingleOrDefaultAsync(t => t.Id == id, cancellationToken);
}
