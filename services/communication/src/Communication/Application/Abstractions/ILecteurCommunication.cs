using BuildingBlocks.Application.Lecture;
using Communication.Application.Annonces.Queries.ListerAnnonces;
using Communication.Application.Annonces.Queries.ListerRendezVous;
using Communication.Application.Messagerie.Queries.MesConversations;
using Communication.Application.Messagerie.Queries.RechercherParents;
using Communication.Application.Notifications.Queries.MesNotifications;

namespace Communication.Application.Abstractions;

/// <summary>Modèles de lecture de l'utilisateur dans l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurCommunication
{
    Task<Page<ConversationDto>> ConversationsAsync(Guid utilisateur, Pagination pagination, CancellationToken cancellationToken);

    /// <summary>Plus récentes d'abord ; depuis : créées strictement après cet instant.</summary>
    Task<Page<NotificationDto>> NotificationsAsync(Guid utilisateur, DateTimeOffset? depuis, Pagination pagination, CancellationToken cancellationToken);

    Task<IReadOnlyList<AnnonceDto>> AnnoncesAsync(CancellationToken cancellationToken);

    /// <summary>Tous les rendez-vous de l'école, ou ceux d'un demandeur.</summary>
    Task<IReadOnlyList<RendezVousDto>> RendezVousAsync(Guid? demandeur, CancellationToken cancellationToken);

    /// <summary>Parents avec compte d'élèves dont le nom contient la recherche.</summary>
    Task<IReadOnlyList<ParentDestinataireDto>> ParentsAsync(string recherche, CancellationToken cancellationToken);

    /// <summary>Classes des élèves donnés (annuaire reçu de Scolarite).</summary>
    Task<IReadOnlyList<Guid>> ClassesDesElevesAsync(IReadOnlyCollection<Guid> eleves, CancellationToken cancellationToken);
}
