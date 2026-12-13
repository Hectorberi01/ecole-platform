using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Infrastructure.Persistence.Repositories;

/// <summary>Incrément atomique (MERGE HOLDLOCK) : pas de doublon même en concurrence.</summary>
internal sealed class MatriculeGenerator(ScolariteDbContext db) : IMatriculeGenerator
{
    public async Task<Matricule> NextAsync(EcoleId ecole, int annee, CancellationToken cancellationToken)
    {
        var numero = await db.PremierAsync<int>(
            """
            MERGE [ecole].[matricule_sequences] WITH (HOLDLOCK) AS s
            USING (SELECT @tenant AS tenant_id, @annee AS annee) AS v ON s.tenant_id = v.tenant_id AND s.annee = v.annee
            WHEN MATCHED THEN UPDATE SET dernier = s.dernier + 1
            WHEN NOT MATCHED THEN INSERT (tenant_id, annee, dernier) VALUES (v.tenant_id, v.annee, 1)
            OUTPUT inserted.dernier;
            """,
            new { tenant = ecole.Value, annee },
            cancellationToken);
        return Matricule.Generer(annee, numero);
    }
}
