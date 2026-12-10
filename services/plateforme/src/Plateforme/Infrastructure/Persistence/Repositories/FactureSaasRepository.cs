using BuildingBlocks.Persistence.Lecture;
using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class FactureSaasRepository(PlateformeDbContext db) : IFactureSaasRepository
{
    public void Add(FactureSaas facture) => db.Set<FactureSaas>().Add(facture);

    public Task<FactureSaas?> GetAsync(FactureSaasId id, CancellationToken cancellationToken) =>
        db.Set<FactureSaas>().SingleOrDefaultAsync(f => f.Id == id, cancellationToken);

    // Compteur annuel incrémenté sous verrou de ligne (upsert atomique).
    public async Task<int> ProchaineSequenceAsync(int annee, CancellationToken cancellationToken) =>
        await db.PremierAsync<int>(
            """
            INSERT INTO sequences_factures (annee, valeur) VALUES (@annee, 1)
            ON CONFLICT (annee) DO UPDATE SET valeur = sequences_factures.valeur + 1
            RETURNING valeur
            """,
            new { annee },
            cancellationToken);

    public async Task<IReadOnlyList<FactureSaas>> EchuesAsync(DateOnly date, CancellationToken cancellationToken) =>
        await db.Set<FactureSaas>().Where(f => f.Statut == StatutFactureSaas.Emise && f.Echeance < date).ToListAsync(cancellationToken);
}
