using BuildingBlocks.Persistence.Lecture;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;
using Finance.Domain.Encaissement;

namespace Finance.Infrastructure.Persistence.Repositories;

/// <summary>
/// Série par poste de caisse et par année : upsert sous verrou de ligne, dans la transaction de la commande
/// (un numéro n'est consommé que si le paiement est enregistré : pas de trou).
/// </summary>
internal sealed class GenerateurNumeroRecu(FinanceDbContext db) : IGenerateurNumeroRecu
{
    public async Task<NumeroRecu> ProchainAsync(PosteCaisse poste, int annee, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(poste);
        var sequence = await db.PremierAsync<int>(
            """
            INSERT INTO series_recus (tenant_id, poste, annee, dernier)
            VALUES (NULLIF(current_setting('app.tenant_id', true), '')::uuid, @poste, @annee, 1)
            ON CONFLICT (tenant_id, poste, annee) DO UPDATE SET dernier = series_recus.dernier + 1
            RETURNING dernier
            """,
            new { poste = poste.Code, annee },
            cancellationToken);
        return NumeroRecu.Generer(poste, annee, sequence);
    }
}
