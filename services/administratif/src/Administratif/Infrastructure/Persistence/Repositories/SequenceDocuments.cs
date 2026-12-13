using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Persistence.Lecture;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class SequenceDocuments(AdministratifDbContext db) : ISequenceDocuments
{
    // Compteur par école, type et année : MERGE sous verrou (HOLDLOCK), dans la transaction de la commande.
    public async Task<int> ProchaineAsync(TypeDocument type, int annee, CancellationToken cancellationToken) =>
        await db.PremierAsync<int>(
            """
            MERGE sequences_documents WITH (HOLDLOCK) AS s
            USING (SELECT CAST(SESSION_CONTEXT(N'tenant_id') AS uniqueidentifier) AS tenant_id, @type AS type, @annee AS annee) AS v
                ON s.tenant_id = v.tenant_id AND s.type = v.type AND s.annee = v.annee
            WHEN MATCHED THEN UPDATE SET dernier = s.dernier + 1
            WHEN NOT MATCHED THEN INSERT (tenant_id, type, annee, dernier) VALUES (v.tenant_id, v.type, v.annee, 1)
            OUTPUT inserted.dernier;
            """,
            new { type = type.ToString(), annee },
            cancellationToken);
}
