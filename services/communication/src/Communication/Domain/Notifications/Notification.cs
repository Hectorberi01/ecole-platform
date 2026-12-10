using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Domain.Modeles;

namespace Communication.Domain.Notifications;

/// <summary>Message à remettre à un destinataire (CO-01) : on essaie les canaux choisis par SelecteurCanal jusqu'au succès.</summary>
public sealed class Notification : AggregateRoot<NotificationId>, ITenantOwned
{
    public const int TentativesMaximum = 4;

    private readonly List<TentativeEnvoi> _tentatives = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Notification()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Notification(NotificationId id, Guid tenantId, Destinataire destinataire, EvenementDeclencheur evenement, string contenu, DateTimeOffset creeeLe)
        : base(id)
    {
        TenantId = tenantId;
        Destinataire = destinataire;
        Evenement = evenement;
        Contenu = contenu;
        CreeeLe = creeeLe;
        Statut = StatutNotification.EnAttente;
    }

    public Guid TenantId { get; private set; }

    public Destinataire Destinataire { get; private set; }

    public EvenementDeclencheur Evenement { get; private set; }

    /// <summary>Texte rendu à partir du modèle de l'école.</summary>
    public string Contenu { get; private set; }

    public StatutNotification Statut { get; private set; }

    public DateTimeOffset CreeeLe { get; private set; }

    public IReadOnlyCollection<TentativeEnvoi> Tentatives => _tentatives.AsReadOnly();

    public IReadOnlyCollection<Canal> CanauxEnEchec => _tentatives.Where(t => !t.Reussie).Select(t => t.Canal).Distinct().ToList();

    public NombreSegmentsSms SegmentsSms => NombreSegmentsSms.Pour(Contenu);

    public static Result<Notification> Creer(EcoleId ecole, Destinataire destinataire, EvenementDeclencheur evenement, string contenu, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(destinataire);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(contenu))
        {
            return NotificationsErrors.ContenuVide;
        }

        return new Notification(NotificationId.Nouveau(), ecole.Value, destinataire, evenement, contenu.Trim(), temps.GetUtcNow());
    }

    /// <summary>
    /// Le fournisseur confirme la remise ; un SMS compte ses segments pour le décompte des crédits (CO-03).
    /// segmentsAchetes : part prise sur les crédits achetés, débitée du portefeuille de la Plateforme.
    /// </summary>
    public Result EnregistrerSucces(Canal canal, TimeProvider temps, int segmentsAchetes = 0)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutNotification.EnAttente)
        {
            return Result.Failure(NotificationsErrors.DejaTraitee(Statut));
        }

        var maintenant = temps.GetUtcNow();
        _tentatives.Add(TentativeEnvoi.Creer(canal, true, null, maintenant));
        Statut = StatutNotification.Envoyee;
        Raise(new NotificationEnvoyee(Id, TenantId, canal, canal == Canal.Sms ? SegmentsSms.Valeur : 0, canal == Canal.Sms ? segmentsAchetes : 0, maintenant));
        return Result.Success();
    }

    /// <summary>Reste en attente pour un repli sur un autre canal, sauf au-delà du nombre maximal de tentatives.</summary>
    public Result EnregistrerEchec(Canal canal, string erreur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutNotification.EnAttente)
        {
            return Result.Failure(NotificationsErrors.DejaTraitee(Statut));
        }

        if (string.IsNullOrWhiteSpace(erreur))
        {
            return Result.Failure(NotificationsErrors.RaisonObligatoire);
        }

        var maintenant = temps.GetUtcNow();
        _tentatives.Add(TentativeEnvoi.Creer(canal, false, erreur.Trim(), maintenant));
        if (_tentatives.Count >= TentativesMaximum)
        {
            Echouer($"{TentativesMaximum} tentatives sans succès", maintenant);
        }

        return Result.Success();
    }

    /// <summary>Plus aucun canal possible (destinataire injoignable, désinscrit, quota SMS épuisé).</summary>
    public Result Abandonner(string raison, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutNotification.EnAttente)
        {
            return Result.Failure(NotificationsErrors.DejaTraitee(Statut));
        }

        if (string.IsNullOrWhiteSpace(raison))
        {
            return Result.Failure(NotificationsErrors.RaisonObligatoire);
        }

        Echouer(raison.Trim(), temps.GetUtcNow());
        return Result.Success();
    }

    private void Echouer(string raison, DateTimeOffset maintenant)
    {
        Statut = StatutNotification.Echouee;
        Raise(new NotificationEchouee(Id, TenantId, raison, maintenant));
    }
}
