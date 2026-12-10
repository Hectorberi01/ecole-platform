using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class PortefeuilleSmsRepository(PlateformeDbContext db) : IPortefeuilleSmsRepository
{
    public void Add(PortefeuilleSms portefeuille) => db.Set<PortefeuilleSms>().Add(portefeuille);

    public Task<PortefeuilleSms?> DeLEcoleAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        db.Set<PortefeuilleSms>().SingleOrDefaultAsync(p => p.Ecole == ecole, cancellationToken);
}
