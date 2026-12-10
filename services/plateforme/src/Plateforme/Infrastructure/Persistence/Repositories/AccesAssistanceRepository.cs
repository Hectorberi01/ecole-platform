using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class AccesAssistanceRepository(PlateformeDbContext db) : IAccesAssistanceRepository
{
    public void Add(AccesAssistance acces) => db.Set<AccesAssistance>().Add(acces);

    public Task<AccesAssistance?> GetAsync(AccesAssistanceId id, CancellationToken cancellationToken) =>
        db.Set<AccesAssistance>().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);
}
