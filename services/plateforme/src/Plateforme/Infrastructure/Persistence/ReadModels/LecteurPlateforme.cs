using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Persistence.Lecture;
using Plateforme.Application.Abstractions;
using Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;
using Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Infrastructure.Persistence.ReadModels;

/// <summary>Lectures SQL (Dapper) : liste des écoles clientes et consommation d'une école.</summary>
internal sealed class LecteurPlateforme(PlateformeDbContext db) : ILecteurPlateforme
{
    private const string AbonnementEnCours = "LEFT JOIN abonnements a ON a.ecole_id = e.id AND a.statut <> 'Resilie' LEFT JOIN offres o ON o.id = a.offre_id";

    private const string DernierEffectif =
        "LEFT JOIN LATERAL (SELECT cardinality(f.eleves) AS nombre FROM effectifs_factures f WHERE f.ecole_id = e.id ORDER BY f.ouvert_le DESC LIMIT 1) ef ON true";

    public async Task<Page<EcoleClienteDto>> EcolesClientesAsync(StatutEcoleCliente? statut, string? recherche, Pagination pagination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var parametres = new { statut = statut?.ToString(), recherche = recherche is null ? null : $"%{recherche}%", taille = pagination.Taille, saut = pagination.Saut };
        const string filtre = "WHERE (@statut IS NULL OR e.statut = @statut) AND (@recherche IS NULL OR e.nom ILIKE @recherche)";
        var total = await db.PremierAsync<int>($"SELECT count(*) FROM ecoles_clientes e {filtre}", parametres, cancellationToken);
        var lignes = await db.ListeAsync<EcoleClienteDto>(
            $"""
            SELECT e.id, e.nom, e.ville, e.pays, e.statut, e.fin_essai, o.nom AS offre, COALESCE(ef.nombre, 0) AS eleves_factures
            FROM ecoles_clientes e {AbonnementEnCours} {DernierEffectif}
            {filtre}
            ORDER BY e.nom, e.id
            LIMIT @taille OFFSET @saut
            """,
            parametres,
            cancellationToken);
        return new Page<EcoleClienteDto>(lignes, total, pagination.Page, pagination.Taille);
    }

    public async Task<ConsommationDto> ConsommationAsync(Guid ecole, DateOnly mois, CancellationToken cancellationToken)
    {
        var debut = new DateTimeOffset(mois.Year, mois.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var ligne = await db.PremierAsync<ConsommationDto>(
            $"""
            SELECT e.id AS ecole_id, e.statut, o.nom AS offre, a.debut AS debut_abonnement, a.fin AS fin_abonnement,
                   COALESCE(ef.nombre, 0) AS eleves_factures,
                   COALESCE(p.solde, 0) AS solde_sms,
                   COALESCE((SELECT sum(d.credits) FROM debits_sms d WHERE d.portefeuille_sms_id = p.id AND d.debite_le >= @debut AND d.debite_le < @fin), 0)::int AS sms_du_mois,
                   COALESCE((SELECT sum(
                       COALESCE((SELECT sum(l.quantite * l.prix_unitaire) FROM lignes_facture l WHERE l.facture_saas_id = f.id), 0)
                       - f.paye
                       - COALESCE((SELECT sum(av.montant) FROM avoirs av WHERE av.facture_saas_id = f.id), 0))
                     FROM factures_saas f WHERE f.ecole_id = e.id), 0)::bigint AS reste_du
            FROM ecoles_clientes e {AbonnementEnCours} {DernierEffectif}
            LEFT JOIN portefeuilles_sms p ON p.ecole_id = e.id
            WHERE e.id = @ecole
            """,
            new { ecole, debut, fin = debut.AddMonths(1) },
            cancellationToken);
        return ligne ?? throw new InvalidOperationException($"École cliente {ecole} introuvable.");
    }
}
