using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Communication.Application.Abstractions;
using Communication.Application.Messagerie.Queries.MesConversations;
using Communication.Application.Notifications.Queries.MesNotifications;

namespace Communication.Infrastructure.Persistence.ReadModels;

/// <summary>Conversations et notifications de l'utilisateur dans l'école courante (SQL).</summary>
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
        var total = await db.PremierAsync<int>($"SELECT count(*)::int {mesConversations} WHERE c.tenant_id = @tenant", parametres, cancellationToken);
        var lignes = await db.ListeAsync<LigneConversation>(
            $"""
            SELECT c.id, c.sujet, dernier.texte AS dernier_message, dernier.envoye_le AS dernier_message_le,
                   (SELECT count(*) FROM messages m
                    WHERE m.conversation_id = c.id AND m.auteur_id <> @utilisateur AND (p.lu_jusqu_a IS NULL OR m.envoye_le > p.lu_jusqu_a))::int AS non_lus
            {mesConversations}
            CROSS JOIN LATERAL (SELECT m.texte, m.envoye_le FROM messages m WHERE m.conversation_id = c.id ORDER BY m.envoye_le DESC LIMIT 1) dernier
            WHERE c.tenant_id = @tenant
            ORDER BY dernier.envoye_le DESC
            LIMIT @taille OFFSET @saut
            """,
            parametres,
            cancellationToken);
        return new Page<ConversationDto>(
            lignes.Select(l => new ConversationDto(l.Id, l.Sujet, l.DernierMessage, Utc(l.DernierMessageLe), l.NonLus)).ToList(), total, pagination.Page, pagination.Taille);
    }

    public async Task<Page<NotificationDto>> NotificationsAsync(Guid utilisateur, DateTimeOffset? depuis, Pagination pagination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var parametres = new { tenant = tenant.RequireTenantId(), utilisateur, depuis, taille = pagination.Taille, saut = pagination.Saut };
        const string filtre = "WHERE n.tenant_id = @tenant AND n.utilisateur_id = @utilisateur AND (@depuis::timestamptz IS NULL OR n.creee_le > @depuis)";
        var total = await db.PremierAsync<int>($"SELECT count(*)::int FROM notifications n {filtre}", parametres, cancellationToken);
        var lignes = await db.ListeAsync<LigneNotification>(
            $"""
            SELECT n.id, n.evenement, n.contenu, n.statut,
                   (SELECT t.canal FROM tentatives_envoi t WHERE t.notification_id = n.id ORDER BY t.reussie DESC, t.tentee_le DESC LIMIT 1) AS canal,
                   n.creee_le
            FROM notifications n {filtre}
            ORDER BY n.creee_le DESC
            LIMIT @taille OFFSET @saut
            """,
            parametres,
            cancellationToken);
        return new Page<NotificationDto>(
            lignes.Select(l => new NotificationDto(l.Id, l.Evenement, l.Contenu, l.Statut, l.Canal, Utc(l.CreeeLe))).ToList(), total, pagination.Page, pagination.Taille);
    }

    // Npgsql rend timestamptz en DateTime UTC.
    private static DateTimeOffset Utc(DateTime instant) => new(DateTime.SpecifyKind(instant, DateTimeKind.Utc));

    private sealed record LigneConversation(Guid Id, string Sujet, string DernierMessage, DateTime DernierMessageLe, int NonLus);

    private sealed record LigneNotification(Guid Id, string Evenement, string Contenu, string Statut, string? Canal, DateTime CreeeLe);
}
