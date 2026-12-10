using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Infrastructure.Persistence.Repositories;

/// <summary>Incrément atomique (upsert) : pas de doublon même en concurrence.</summary>
internal sealed class MatriculeGenerator(ScolariteDbContext db) : IMatriculeGenerator
{
    public async Task<Matricule> NextAsync(EcoleId ecole, int annee, CancellationToken cancellationToken)
    {
        var numero = await db.PremierAsync<int>(
            """
            INSERT INTO ecole.matricule_sequences (tenant_id, annee, dernier) VALUES (@tenant, @annee, 1)
            ON CONFLICT (tenant_id, annee) DO UPDATE SET dernier = matricule_sequences.dernier + 1
            RETURNING dernier
            """,
            new { tenant = ecole.Value, annee },
            cancellationToken);
        return Matricule.Generer(annee, numero);
    }
}
