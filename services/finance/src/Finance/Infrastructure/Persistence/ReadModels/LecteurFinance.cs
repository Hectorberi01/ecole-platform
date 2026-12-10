using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Finance.Application.Abstractions;
using Finance.Application.Caisse.Queries.JournalDeCaisse;
using Finance.Application.Encaissement.Queries.VerifierRecu;
using Finance.Application.Facturation.Queries.ImpayesParClasse;
using Finance.Application.Facturation.Queries.ObtenirSoldeEleve;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.ReadModels;

/// <summary>Lectures SQL de l'école courante ; la vérification de reçu passe par une policy RLS dédiée (jeton).</summary>
internal sealed class LecteurFinance(FinanceDbContext db, ITenantContext tenant) : ILecteurFinance
{
    public async Task<SoldeEleveDto?> SoldeEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), eleve };
        if (await db.PremierAsync<Guid?>("SELECT id FROM comptes_eleves WHERE tenant_id = @tenant AND eleve_id = @eleve", parametres, cancellationToken) is null)
        {
            return null;
        }

        var echeances = await db.ListeAsync<EcheanceDto>(
            """
            SELECT e.echeancier_id, e.libelle, e.montant, e.montant_paye AS paye, e.date_limite, e.statut
            FROM echeances e JOIN echeanciers ec ON ec.id = e.echeancier_id
            WHERE ec.tenant_id = @tenant AND ec.eleve_id = @eleve AND e.statut <> 'Annulee'
            ORDER BY e.date_limite, e.numero
            """,
            parametres,
            cancellationToken);
        var du = echeances.Sum(e => e.Montant);
        var paye = echeances.Sum(e => e.Paye);
        return new SoldeEleveDto(eleve, du, paye, du - paye, echeances.ToList());
    }

    public async Task<JournalCaisseDto?> JournalDeCaisseAsync(Guid session, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), session };
        var entete = await db.PremierAsync<LigneSession>(
            "SELECT id, poste, statut, fond_initial, montant_compte, ecart FROM sessions_caisse WHERE tenant_id = @tenant AND id = @session",
            parametres,
            cancellationToken);
        if (entete is null)
        {
            return null;
        }

        var lignes = await db.ListeAsync<LigneJournalDto>(
            "SELECT numero_recu, montant, est_annule AS annule FROM encaissements_especes WHERE session_de_caisse_id = @session ORDER BY numero_recu",
            parametres,
            cancellationToken);
        return new JournalCaisseDto(
            entete.Id, entete.Poste, entete.Statut, entete.FondInitial, lignes.Where(l => !l.Annule).Sum(l => l.Montant), entete.MontantCompte, entete.Ecart, lignes.ToList());
    }

    public async Task<IReadOnlyList<ImpayeDto>> ImpayesAsync(Guid? classe, DateOnly aujourdhui, CancellationToken cancellationToken) =>
        await db.ListeAsync<ImpayeDto>(
            """
            SELECT cl.classe_id, cl.nom AS classe, ec.eleve_id, COALESCE(ce.nom_complet, ce.matricule, '') AS eleve,
                   sum(e.montant - e.montant_paye)::bigint AS en_retard, min(e.date_limite) AS plus_ancienne_echeance
            FROM echeances e
            JOIN echeanciers ec ON ec.id = e.echeancier_id
            JOIN inscriptions_connues i ON i.inscription_id = ec.inscription_id
            JOIN classes_connues cl ON cl.classe_id = i.classe_id
            LEFT JOIN comptes_eleves ce ON ce.eleve_id = ec.eleve_id AND ce.tenant_id = ec.tenant_id
            WHERE ec.tenant_id = @tenant AND e.statut IN ('AVenir', 'EnRetard') AND e.date_limite < @aujourdhui
              AND (@classe::uuid IS NULL OR cl.classe_id = @classe)
            GROUP BY cl.classe_id, cl.nom, ec.eleve_id, ce.nom_complet, ce.matricule
            HAVING sum(e.montant - e.montant_paye) > 0
            ORDER BY cl.nom, eleve
            """,
            new { tenant = tenant.RequireTenantId(), classe, aujourdhui },
            cancellationToken);

    // Sans école : app.verification_recu ne rend visible que le reçu de ce jeton (et son paiement).
    public async Task<RecuVerifieDto?> RecuAsync(string jeton, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.PremierAsync<string>("SELECT set_config('app.verification_recu', @jeton, true)", new { jeton }, cancellationToken);
        var ligne = await db.PremierAsync<LigneRecu>(
            """
            SELECT r.numero, COALESCE(ec.nom, '') AS ecole, p.montant, p.montant_devise AS devise, r.emis_le, r.annule_le IS NOT NULL AS annule
            FROM recus r
            JOIN paiements p ON p.id = r.paiement_id
            LEFT JOIN ecoles_connues ec ON ec.ecole_id = p.tenant_id
            WHERE r.jeton_verification = @jeton
            """,
            new { jeton },
            cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ligne is null ? null : new RecuVerifieDto(ligne.Numero, ligne.Ecole, ligne.Montant, ligne.Devise.Trim(), new DateTimeOffset(DateTime.SpecifyKind(ligne.EmisLe, DateTimeKind.Utc)), ligne.Annule);
    }

    private sealed record LigneSession(Guid Id, string Poste, string Statut, long FondInitial, long? MontantCompte, long? Ecart);

    private sealed record LigneRecu(string Numero, string Ecole, long Montant, string Devise, DateTime EmisLe, bool Annule);
}
