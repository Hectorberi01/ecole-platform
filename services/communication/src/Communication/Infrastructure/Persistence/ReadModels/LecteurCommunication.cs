using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Communication.Application.Abstractions;
using Communication.Application.Annonces.Queries.ListerAnnonces;
using Communication.Application.Annonces.Queries.ListerRendezVous;
using Communication.Application.Messagerie.Queries.MesConversations;
using Communication.Application.Messagerie.Queries.RechercherParents;
using Communication.Application.Notifications.Queries.MesNotifications;

namespace Communication.Infrastructure.Persistence.ReadModels;

/// <summary>Conversations et notifications de l'utilisateur, annonces et rendez-vous de l'école courante (SQL).</summary>
internal sealed class LecteurCommunication(CommunicationDbContext db, ITenantContext tenant) : ILecteurCommunication
{
    public async Task<Page<ConversationDto>> ConversationsAsync(Guid utilisateur, Pagination pagination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var parametres = new { tenant = tenant.RequireTenantId(), utilisateur, taille = pagination.Taille, saut = pagination.Saut };
        const string mesConversations = """
            FROM conversations c
            JOIN participants p ON p.conversation_id = c.id AND p.utilisateur_id = @utilisateur
            """;
        var total = await db.PremierAsync<int>($"SELECT COUNT(*) {mesConversations} WHERE c.tenant_id = @tenant", parametres, cancellationToken);
        var lignes = await db.ListeAsync<LigneConversation>(
            $"""
            SELECT c.id, c.sujet, dernier.texte AS dernier_message, dernier.envoye_le AS dernier_message_le,
                   (SELECT COUNT(*) FROM messages m
                    WHERE m.conversation_id = c.id AND m.auteur_id <> @utilisateur AND (p.lu_jusqu_a IS NULL OR m.envoye_le > p.lu_jusqu_a)) AS non_lus
            {mesConversations}
            CROSS APPLY (SELECT TOP (1) m.texte, m.envoye_le FROM messages m WHERE m.conversation_id = c.id ORDER BY m.envoye_le DESC) dernier
            WHERE c.tenant_id = @tenant
            ORDER BY dernier.envoye_le DESC
            OFFSET @saut ROWS FETCH NEXT @taille ROWS ONLY
            """,
            parametres,
            cancellationToken);
        return new Page<ConversationDto>(
            lignes.Select(l => new ConversationDto(l.Id, l.Sujet, l.DernierMessage, l.DernierMessageLe, l.NonLus)).ToList(), total, pagination.Page, pagination.Taille);
    }

    public async Task<Page<NotificationDto>> NotificationsAsync(Guid utilisateur, DateTimeOffset? depuis, Pagination pagination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var parametres = new { tenant = tenant.RequireTenantId(), utilisateur, depuis, taille = pagination.Taille, saut = pagination.Saut };
        const string filtre = "WHERE n.tenant_id = @tenant AND n.utilisateur_id = @utilisateur AND (@depuis IS NULL OR n.creee_le > @depuis)";
        var total = await db.PremierAsync<int>($"SELECT COUNT(*) FROM notifications n {filtre}", parametres, cancellationToken);
        var lignes = await db.ListeAsync<LigneNotification>(
            $"""
            SELECT n.id, n.evenement, n.contenu, n.statut,
                   (SELECT TOP (1) t.canal FROM tentatives_envoi t WHERE t.notification_id = n.id ORDER BY t.reussie DESC, t.tentee_le DESC) AS canal,
                   n.creee_le
            FROM notifications n {filtre}
            ORDER BY n.creee_le DESC
            OFFSET @saut ROWS FETCH NEXT @taille ROWS ONLY
            """,
            parametres,
            cancellationToken);
        return new Page<NotificationDto>(
            lignes.Select(l => new NotificationDto(l.Id, l.Evenement, l.Contenu, l.Statut, l.Canal, l.CreeeLe)).ToList(), total, pagination.Page, pagination.Taille);
    }

    public async Task<IReadOnlyList<AnnonceDto>> AnnoncesAsync(CancellationToken cancellationToken)
    {
        var lignes = await db.ListeAsync<LigneAnnonce>(
            "SELECT id, titre, corps, cible, auteur_id, publiee_le FROM annonces WHERE tenant_id = @tenant AND publiee_le IS NOT NULL ORDER BY publiee_le DESC",
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);

        // Cible stockée « Type » ou « Classes:id1,id2 » (voir AnnonceConfiguration).
        return lignes
            .Select(l =>
            {
                var parties = l.Cible.Split(':', 2);
                var classes = parties.Length > 1 ? parties[1].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList() : [];
                return new AnnonceDto(l.Id, l.Titre, l.Corps, parties[0], classes, l.AuteurId, l.PublieeLe);
            })
            .ToList();
    }

    public async Task<IReadOnlyList<RendezVousDto>> RendezVousAsync(Guid? demandeur, CancellationToken cancellationToken) =>
        await db.ListeAsync<RendezVousDto>(
            """
            SELECT r.id, r.demandeur_id,
                   (SELECT TOP (1) t.nom FROM annuaire_tuteurs t WHERE t.utilisateur_id = r.demandeur_id AND t.tenant_id = r.tenant_id) AS demandeur,
                   r.interlocuteur_id, r.eleve_id,
                   (SELECT TOP (1) CONCAT(e.prenoms, N' ', e.nom) FROM annuaire_eleves e WHERE e.eleve_id = r.eleve_id AND e.tenant_id = r.tenant_id) AS eleve,
                   r.objet, r.debut, CAST(DATEDIFF(MINUTE, CAST('00:00' AS time), r.duree) AS int) AS duree_minutes, r.statut, r.motif
            FROM rendez_vous r
            WHERE r.tenant_id = @tenant AND (@demandeur IS NULL OR r.demandeur_id = @demandeur)
            ORDER BY CASE r.statut WHEN 'Demande' THEN 0 ELSE 1 END, r.debut
            """,
            new { tenant = tenant.RequireTenantId(), demandeur },
            cancellationToken);

    public async Task<IReadOnlyList<ParentDestinataireDto>> ParentsAsync(string recherche, CancellationToken cancellationToken) =>
        await db.ListeAsync<ParentDestinataireDto>(
            """
            SELECT TOP (20) t.utilisateur_id, t.nom, e.eleve_id, CONCAT(e.prenoms, N' ', e.nom) AS eleve
            FROM annuaire_tuteurs t JOIN annuaire_eleves e ON e.eleve_id = t.eleve_id AND e.tenant_id = t.tenant_id
            WHERE t.tenant_id = @tenant AND t.utilisateur_id IS NOT NULL
              AND (e.nom LIKE N'%' + @recherche + N'%' OR e.prenoms LIKE N'%' + @recherche + N'%')
            ORDER BY e.nom, e.prenoms, t.nom
            """,
            new { tenant = tenant.RequireTenantId(), recherche },
            cancellationToken);

    public async Task<IReadOnlyList<Guid>> ClassesDesElevesAsync(IReadOnlyCollection<Guid> eleves, CancellationToken cancellationToken) =>
        eleves.Count == 0
            ? []
            : await db.ListeAsync<Guid>(
                "SELECT DISTINCT classe_id FROM annuaire_eleves WHERE tenant_id = @tenant AND eleve_id IN @eleves AND classe_id IS NOT NULL",
                new { tenant = tenant.RequireTenantId(), eleves },
                cancellationToken);

    private sealed record LigneConversation(Guid Id, string Sujet, string DernierMessage, DateTimeOffset DernierMessageLe, int NonLus);

    private sealed record LigneNotification(Guid Id, string Evenement, string Contenu, string Statut, string? Canal, DateTimeOffset CreeeLe);

    private sealed record LigneAnnonce(Guid Id, string Titre, string Corps, string Cible, Guid AuteurId, DateTimeOffset PublieeLe);
}
