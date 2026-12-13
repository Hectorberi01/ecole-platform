using BuildingBlocks.Persistence.Lecture;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;
using Finance.Domain.Encaissement;

namespace Finance.Infrastructure.Persistence.Repositories;

/// <summary>
/// Série par poste de caisse et par année : MERGE sous verrou (HOLDLOCK), dans la transaction de la commande
/// (un numéro n'est consommé que si le paiement est enregistré : pas de trou).
/// </summary>
internal sealed class GenerateurNumeroRecu(FinanceDbContext db) : IGenerateurNumeroRecu
{
    public async Task<NumeroRecu> ProchainAsync(PosteCaisse poste, int annee, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(poste);
        var sequence = await db.PremierAsync<int>(
            """
            MERGE series_recus WITH (HOLDLOCK) AS s
            USING (SELECT CAST(SESSION_CONTEXT(N'tenant_id') AS uniqueidentifier) AS tenant_id, @poste AS poste, @annee AS annee) AS v
                ON s.tenant_id = v.tenant_id AND s.poste = v.poste AND s.annee = v.annee
            WHEN MATCHED THEN UPDATE SET dernier = s.dernier + 1
            WHEN NOT MATCHED THEN INSERT (tenant_id, poste, annee, dernier) VALUES (v.tenant_id, v.poste, v.annee, 1)
            OUTPUT inserted.dernier;
            """,
            new { poste = poste.Code, annee },
            cancellationToken);
        return NumeroRecu.Generer(poste, annee, sequence);
    }
}
