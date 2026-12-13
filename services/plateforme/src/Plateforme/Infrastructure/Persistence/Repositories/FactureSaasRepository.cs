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

    // Compteur annuel incrémenté sous verrou (MERGE HOLDLOCK).
    public async Task<int> ProchaineSequenceAsync(int annee, CancellationToken cancellationToken) =>
        await db.PremierAsync<int>(
            """
            MERGE sequences_factures WITH (HOLDLOCK) AS s
            USING (SELECT @annee AS annee) AS v ON s.annee = v.annee
            WHEN MATCHED THEN UPDATE SET valeur = s.valeur + 1
            WHEN NOT MATCHED THEN INSERT (annee, valeur) VALUES (v.annee, 1)
            OUTPUT inserted.valeur;
            """,
            new { annee },
            cancellationToken);

    public async Task<IReadOnlyList<FactureSaas>> EchuesAsync(DateOnly date, CancellationToken cancellationToken) =>
        await db.Set<FactureSaas>().Where(f => f.Statut == StatutFactureSaas.Emise && f.Echeance < date).ToListAsync(cancellationToken);
}
