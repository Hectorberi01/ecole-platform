using Communication.Domain.Modeles;
using Communication.Domain.Notifications;
using Communication.Domain.Preferences;
using Communication.Tests.Domain.Builders;

namespace Communication.Tests.Domain.Notifications;

public sealed class NotificationTests
{
    [Fact]
    public void Un_destinataire_sans_aucun_moyen_de_contact_est_refuse()
    {
        Destinataire.Depuis(Guid.CreateVersion7(), false, null, " ").Error.ShouldBe(NotificationsErrors.DestinataireInjoignable);
    }

    [Fact]
    public void Un_envoi_reussi_leve_NotificationEnvoyee_avec_les_segments_SMS()
    {
        var notification = NotificationBuilder.Absence();

        notification.EnregistrerSucces(Canal.Sms, Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        notification.Statut.ShouldBe(StatutNotification.Envoyee);
        notification.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<NotificationEnvoyee>().SegmentsSms.ShouldBe(1);
    }

    [Fact]
    public void Un_envoi_push_ne_consomme_pas_de_segment()
    {
        var notification = NotificationBuilder.Absence();

        notification.EnregistrerSucces(Canal.Push, Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        notification.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<NotificationEnvoyee>().SegmentsSms.ShouldBe(0);
    }

    [Fact]
    public void Un_echec_laisse_la_notification_en_attente_pour_un_repli()
    {
        var notification = NotificationBuilder.Absence();

        notification.EnregistrerEchec(Canal.Push, "Jeton expiré", Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        notification.Statut.ShouldBe(StatutNotification.EnAttente);
        notification.CanauxEnEchec.ShouldBe([Canal.Push]);
    }

    [Fact]
    public void Au_bout_de_quatre_echecs_la_notification_echoue()
    {
        var notification = NotificationBuilder.Absence();

        for (var i = 0; i < Notification.TentativesMaximum; i++)
        {
            notification.EnregistrerEchec(Canal.Sms, "Opérateur indisponible", Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();
        }

        notification.Statut.ShouldBe(StatutNotification.Echouee);
        notification.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<NotificationEchouee>();
    }

    [Fact]
    public void Une_notification_envoyee_ne_change_plus()
    {
        var notification = NotificationBuilder.Absence();
        notification.EnregistrerSucces(Canal.Push, Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        notification.EnregistrerEchec(Canal.Sms, "x", Temps.Au(2026, 10, 5)).Error.ShouldBe(NotificationsErrors.DejaTraitee(StatutNotification.Envoyee));
    }

    [Fact]
    public void Le_selecteur_essaie_le_push_puis_se_replie_sur_le_SMS()
    {
        var notification = NotificationBuilder.Absence();

        SelecteurCanal.Choisir(notification, null, quotaSmsDisponible: true).ShouldBe(Canal.Push);
        notification.EnregistrerEchec(Canal.Push, "Jeton expiré", Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();
        SelecteurCanal.Choisir(notification, null, quotaSmsDisponible: true).ShouldBe(Canal.Sms);
    }

    [Fact]
    public void Sans_quota_SMS_ni_autre_canal_le_selecteur_ne_propose_rien()
    {
        var notification = NotificationBuilder.Absence(Destinataire.Depuis(NotificationBuilder.Parent, false, "+2290197000001", null).Value);

        SelecteurCanal.Choisir(notification, null, quotaSmsDisponible: false).ShouldBeNull();
        notification.Abandonner("Quota SMS épuisé", Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();
        notification.Statut.ShouldBe(StatutNotification.Echouee);
    }

    [Fact]
    public void Le_selecteur_respecte_les_desinscriptions_du_destinataire()
    {
        var notification = NotificationBuilder.Absence();
        var preferences = PreferencesContact.Creer(Ecoles.LesEtoiles, NotificationBuilder.Parent, Langue.Francais);
        preferences.SeDesinscrire(Canal.Push, null, Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        SelecteurCanal.Choisir(notification, preferences, quotaSmsDisponible: true).ShouldBe(Canal.Sms);
    }

    [Fact]
    public void Les_preferences_d_un_autre_utilisateur_sont_un_bug()
    {
        var preferences = PreferencesContact.Creer(Ecoles.LesEtoiles, Guid.CreateVersion7(), Langue.Francais);

        Should.Throw<ArgumentException>(() => SelecteurCanal.Choisir(NotificationBuilder.Absence(), preferences, true));
    }
}
