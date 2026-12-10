using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Persistence.Lecture;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class SequenceDocuments(AdministratifDbContext db) : ISequenceDocuments
{
    // Compteur par école, type et année : upsert sous verrou de ligne, dans la transaction de la commande.
    public async Task<int> ProchaineAsync(TypeDocument type, int annee, CancellationToken cancellationToken) =>
        await db.PremierAsync<int>(
            """
            INSERT INTO sequences_documents (tenant_id, type, annee, dernier)
            VALUES (NULLIF(current_setting('app.tenant_id', true), '')::uuid, @type, @annee, 1)
            ON CONFLICT (tenant_id, type, annee) DO UPDATE SET dernier = sequences_documents.dernier + 1
            RETURNING dernier
            """,
            new { type = type.ToString(), annee },
            cancellationToken);
}
