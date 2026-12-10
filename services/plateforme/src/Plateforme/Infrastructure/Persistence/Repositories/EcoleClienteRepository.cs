using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class EcoleClienteRepository(PlateformeDbContext db) : IEcoleClienteRepository
{
    public void Add(EcoleCliente ecole) => db.Set<EcoleCliente>().Add(ecole);

    public Task<EcoleCliente?> GetAsync(EcoleId id, CancellationToken cancellationToken) =>
        db.Set<EcoleCliente>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<EcoleCliente>> EssaisExpiresAsync(DateOnly date, CancellationToken cancellationToken) =>
        await db.Set<EcoleCliente>().Where(e => e.Statut == StatutEcoleCliente.EnEssai && e.FinEssai < date).ToListAsync(cancellationToken);
}
