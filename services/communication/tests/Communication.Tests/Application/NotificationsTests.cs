using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Communication.Application;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Application.Messagerie.Commands.EnvoyerMessage;
using Communication.Application.Modeles.Commands.ModifierModeleMessage;
using Communication.Application.Notifications.Commands.PurgerNotifications;
using Communication.Application.Notifications.Envois;
using Communication.Application.Preferences.Commands.ModifierPreferences;
using Communication.Application.Preferences.Commands.RenouvelerQuotaSms;
using Communication.Application.Preferences.Queries.MesPreferences;
using Communication.Domain.Notifications;
using Communication.Tests.Application.Fakes;
using V1 = Communication.Contracts.V1;

namespace Communication.Tests.Application;

public sealed class NotificationsTests : IDisposable
{
    private static readonly Guid Ecole = Guid.CreateVersion7();
    private static readonly Guid Eleve = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = CommunicationDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_code_otp_part_par_sms_hors_quota_de_l_ecole()
    {
        await Recevoir(new Identite.Contracts.V1.OtpDemande(Guid.CreateVersion7(), "+2290197000001", "123456", CommunicationDeTest.Maintenant));

        _app.Fournisseur(Canal.Sms).Envois.ShouldHaveSingleItem().Contenu.ShouldContain("123456");
        _app.Publicateur.De<V1.NotificationEnvoyee>().ShouldHaveSingleItem().Canal.ShouldBe("Sms");
    }

    [Fact]
    public async Task Le_code_de_mot_de_passe_part_par_e_mail_a_l_adresse_du_compte()
    {
        await Recevoir(new Identite.Contracts.V1.ReinitialisationMotDePasseDemandee(Guid.CreateVersion7(), "awa@lesetoiles.bj", "654321", CommunicationDeTest.Maintenant));

        var envoi = _app.Fournisseur(Canal.Email).Envois.ShouldHaveSingleItem();
        envoi.Contenu.ShouldContain("654321");
        _app.Fournisseur(Canal.Sms).Envois.ShouldBeEmpty();
    }

    [Fact]
    public async Task Une_absence_previent_les_parents_par_push_ou_par_sms_sur_le_quota()
    {
        var avecApp = Parent(aLApplication: true);
        var sansApp = Parent(aLApplication: false);
        await Recevoir(new Plateforme.Contracts.V1.CreditsSmsAchetes(Guid.CreateVersion7(), Ecole, 10, 10, CommunicationDeTest.Maintenant));

        await Recevoir(new VieScolaire.Contracts.V1.AbsenceSignalee(Guid.CreateVersion7(), Eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), new DateOnly(2026, 10, 5)));

        _app.Fournisseur(Canal.Push).Envois.ShouldHaveSingleItem().Destinataire.Utilisateur.ShouldBe(avecApp);
        var sms = _app.Fournisseur(Canal.Sms).Envois.ShouldHaveSingleItem();
        sms.Destinataire.Utilisateur.ShouldBe(sansApp);
        sms.Contenu.ShouldBe("Afi Houngbédji est absent(e) le 05/10/2026. Merci de justifier l'absence dans l'application.");
        _app.Service<QuotasEnMemoire>().Tous.Single().Solde.Valeur.ShouldBe(9);
    }

    [Fact]
    public async Task La_relance_d_impaye_part_par_sms_avec_le_montant_et_la_date()
    {
        Parent(aLApplication: false);
        await Recevoir(new Plateforme.Contracts.V1.CreditsSmsAchetes(Guid.CreateVersion7(), Ecole, 10, 10, CommunicationDeTest.Maintenant));

        await Recevoir(new Finance.Contracts.V1.RelanceImpayeEnvoyee(Guid.CreateVersion7(), Eleve, 45_000, "XOF", new DateOnly(2026, 10, 15), false, CommunicationDeTest.Maintenant));

        var sms = _app.Fournisseur(Canal.Sms).Envois.ShouldHaveSingleItem();
        sms.Contenu.ShouldStartWith("Rappel : la scolarité de Afi Houngbédji reste impayée");
        sms.Contenu.ShouldContain("15/10/2026");
    }

    [Fact]
    public async Task Un_canal_en_panne_passe_au_suivant()
    {
        Parent(aLApplication: true, email: "koffi@exemple.bj");
        _app.Fournisseur(Canal.Push).EnPanne = true;

        await Recevoir(new Evaluation.Contracts.V1.BulletinPublie(Guid.CreateVersion7(), Eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), 1325, 3, 40, CommunicationDeTest.Maintenant));

        _app.Fournisseur(Canal.Email).Envois.ShouldHaveSingleItem();
        _app.Publicateur.De<V1.NotificationEnvoyee>().ShouldHaveSingleItem().Canal.ShouldBe("Email");
    }

    [Fact]
    public async Task Sans_quota_ni_autre_canal_la_notification_est_abandonnee()
    {
        Parent(aLApplication: false);

        await Recevoir(new Finance.Contracts.V1.EcheanceEnRetard(Guid.CreateVersion7(), Guid.CreateVersion7(), Eleve, 25_000, "XOF", new DateOnly(2026, 10, 1), CommunicationDeTest.Maintenant));

        _app.Fournisseur(Canal.Sms).Envois.ShouldBeEmpty();
        _app.Publicateur.De<V1.NotificationEchouee>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Le_modele_de_l_ecole_et_les_preferences_du_parent_sont_respectes()
    {
        var parent = Parent(aLApplication: false, email: "koffi@exemple.bj");
        await Recevoir(new Plateforme.Contracts.V1.CreditsSmsAchetes(Guid.CreateVersion7(), Ecole, 10, 10, CommunicationDeTest.Maintenant));
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new ModifierModeleMessageCommand(EvenementDeclencheurDto.PaiementRecu, LangueDto.Francais, "Merci ! {{montant}} reçus pour {{eleve}} ({{recu}})."))).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        _app.Utilisateur.Id = parent;
        (await _app.Envoyer(new ModifierPreferencesCommand(LangueDto.Francais, [new ChoixCanal(CanalDto.Sms, EvenementDeclencheurDto.PaiementRecu, false)]))).IsSuccess.ShouldBeTrue();
        var lues = (await _app.Envoyer(new MesPreferencesQuery())).Value;
        lues.Desinscriptions.ShouldHaveSingleItem().ShouldBe(new DesinscriptionDto(CanalDto.Sms, EvenementDeclencheurDto.PaiementRecu));

        await Recevoir(new Finance.Contracts.V1.PaiementRecu(
            Guid.CreateVersion7(), Guid.CreateVersion7(), Eleve, 50_000, "XOF", "Especes", null, null, "REC-01-2026-000001", CommunicationDeTest.Maintenant));

        _app.Fournisseur(Canal.Sms).Envois.ShouldBeEmpty();
        _app.Fournisseur(Canal.Email).Envois.ShouldHaveSingleItem().Contenu.ShouldBe("Merci ! 50 000 XOF reçus pour Afi Houngbédji (REC-01-2026-000001).");
    }

    [Fact]
    public async Task Un_parent_ecrit_a_l_enseignant_puis_l_enseignant_repond()
    {
        var parent = Guid.CreateVersion7();
        var enseignant = Guid.CreateVersion7();
        _app.Service<PersonnelEnMemoire>().Membres.Add(enseignant);
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        _app.Utilisateur.Id = parent;
        var conversation = (await _app.Envoyer(new EnvoyerMessageCommand("Bonjour, Afi a-t-elle rendu son devoir ?", Sujet: "Devoir de maths", Destinataires: [enseignant]))).Value;

        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = enseignant;
        (await _app.Envoyer(new EnvoyerMessageCommand("Oui, ce matin.", conversation))).Value.ShouldBe(conversation);

        _app.Publicateur.De<V1.MessageEnvoye>().Select(m => m.AuteurId).ShouldBe([parent, enseignant]);
    }

    [Fact]
    public async Task Un_destinataire_hors_de_l_ecole_est_refuse()
    {
        var parent = Guid.CreateVersion7();
        var autreParent = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var annuaire = _app.Service<AnnuaireEnMemoire>();
        annuaire.ParentsParEleve[eleve] = [autreParent];
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        _app.Utilisateur.Id = parent;

        // Un parent n'écrit qu'au personnel ; personne n'écrit à un compte inconnu de l'école.
        (await _app.Envoyer(new EnvoyerMessageCommand("Bonjour", Sujet: "Sortie", Destinataires: [autreParent]))).Error.ShouldBe(CommunicationErrors.DestinataireHorsEcole);
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        (await _app.Envoyer(new EnvoyerMessageCommand("Bonjour", Sujet: "Devoir", Destinataires: [autreParent]))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new EnvoyerMessageCommand("Bonjour", Sujet: "Devoir", Destinataires: [Guid.CreateVersion7()]))).Error.ShouldBe(CommunicationErrors.DestinataireHorsEcole);
    }

    [Fact]
    public async Task Rien_ne_part_avant_le_commit_et_une_remise_rejouee_n_envoie_pas_deux_fois()
    {
        Parent(aLApplication: true);
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), "BulletinPublie", 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<Evaluation.Contracts.V1.BulletinPublie>>().HandleAsync(
            new Evaluation.Contracts.V1.BulletinPublie(Guid.CreateVersion7(), Eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), 1325, 3, 40, CommunicationDeTest.Maintenant),
            contexte,
            CancellationToken.None);

        // La commande n'a fait que planifier : aucun fournisseur appelé dans sa transaction.
        _app.Fournisseur(Canal.Push).Envois.ShouldBeEmpty();
        var planifiee = _app.Service<FileEnvoisEnMemoire>().Planifiees.ShouldHaveSingleItem();

        (await _app.Envoyer(new RemettreNotificationRequete(planifiee.Notification))).Value.ShouldBeTrue();
        (await _app.Envoyer(new RemettreNotificationRequete(planifiee.Notification))).Value.ShouldBeTrue();

        _app.Fournisseur(Canal.Push).Envois.ShouldHaveSingleItem();
        _app.Publicateur.De<V1.NotificationEnvoyee>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Un_sms_en_echec_rend_le_credit_reserve()
    {
        Parent(aLApplication: false, email: "koffi@exemple.bj");
        await Recevoir(new Plateforme.Contracts.V1.CreditsSmsAchetes(Guid.CreateVersion7(), Ecole, 10, 10, CommunicationDeTest.Maintenant));
        _app.Fournisseur(Canal.Sms).EnPanne = true;

        await Recevoir(new Evaluation.Contracts.V1.BulletinPublie(Guid.CreateVersion7(), Eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), 1325, 3, 40, CommunicationDeTest.Maintenant));

        _app.Fournisseur(Canal.Email).Envois.ShouldHaveSingleItem();
        _app.Service<QuotasEnMemoire>().Tous.Single().Solde.Valeur.ShouldBe(10);
    }

    [Fact]
    public async Task Le_quota_inclus_de_l_offre_est_pris_d_abord_puis_renouvele_chaque_mois()
    {
        Parent(aLApplication: false);
        await Recevoir(new Plateforme.Contracts.V1.AbonnementActive(Guid.CreateVersion7(), Ecole, Guid.CreateVersion7(), 3_000, "XOF", 1, new DateOnly(2026, 9, 1), new DateOnly(2027, 8, 31), CommunicationDeTest.Maintenant));
        await Recevoir(new Plateforme.Contracts.V1.CreditsSmsAchetes(Guid.CreateVersion7(), Ecole, 10, 10, CommunicationDeTest.Maintenant));

        await Recevoir(new Finance.Contracts.V1.EcheanceEnRetard(Guid.CreateVersion7(), Guid.CreateVersion7(), Eleve, 25_000, "XOF", new DateOnly(2026, 10, 1), CommunicationDeTest.Maintenant));
        await Recevoir(new Finance.Contracts.V1.EcheanceEnRetard(Guid.CreateVersion7(), Guid.CreateVersion7(), Eleve, 25_000, "XOF", new DateOnly(2026, 10, 1), CommunicationDeTest.Maintenant));

        // Premier SMS sur le quota inclus (rien pour le portefeuille de la Plateforme), le second sur les achats.
        _app.Publicateur.De<V1.NotificationEnvoyee>().Select(n => n.SegmentsAchetes).ShouldBe([0, 1]);
        _app.Utilisateur.DevientSysteme(Ecole);
        (await _app.Envoyer(new RenouvelerQuotaSmsCommand(new DateOnly(2026, 11, 1)))).Value.ShouldBeTrue();
        (await _app.Envoyer(new RenouvelerQuotaSmsCommand(new DateOnly(2026, 11, 2)))).Value.ShouldBeFalse();
        var quota = _app.Service<QuotasEnMemoire>().Tous.Single();
        (quota.InclusRestant, quota.Achetes).ShouldBe((1, 9));
    }

    [Fact]
    public async Task Un_retard_et_un_paiement_mobile_money_echoue_previennent_les_parents()
    {
        Parent(aLApplication: true);

        await Recevoir(new VieScolaire.Contracts.V1.RetardSignale(Guid.CreateVersion7(), Eleve, Guid.CreateVersion7(), 15, new DateOnly(2026, 10, 5)));
        await Recevoir(new Finance.Contracts.V1.PaiementEchoue(Guid.CreateVersion7(), Eleve, "Refusé par le payeur", CommunicationDeTest.Maintenant));

        var envois = _app.Fournisseur(Canal.Push).Envois.Select(e => e.Contenu).ToList();
        envois.ShouldBe([
            "Afi Houngbédji est arrivé(e) en retard le 05/10/2026.",
            "Le paiement Mobile Money pour Afi Houngbédji n'a pas abouti (Refusé par le payeur). Vous pouvez réessayer depuis l'application.",
        ]);
    }

    [Fact]
    public async Task La_direction_est_alertee_des_credits_sms_bas_des_factures_du_budget_et_des_acces_assistance()
    {
        Parent(aLApplication: true);
        var directeur = Guid.CreateVersion7();
        var annuaire = _app.Service<AnnuaireEnMemoire>();
        annuaire.Contacts[directeur] = new Contact(directeur, true, "+2290197000099", null);
        annuaire.Direction.Add(directeur);

        await Recevoir(new Plateforme.Contracts.V1.SeuilCreditsSmsAtteint(Guid.CreateVersion7(), Ecole, 40, CommunicationDeTest.Maintenant));
        await Recevoir(new Plateforme.Contracts.V1.FactureSaasEmise(Guid.CreateVersion7(), Ecole, "PF-2026-0012", 150_000, "XOF", new DateOnly(2026, 11, 15), CommunicationDeTest.Maintenant));
        await Recevoir(new Plateforme.Contracts.V1.FactureSaasEnRetard(Guid.CreateVersion7(), Ecole, 150_000, "XOF", CommunicationDeTest.Maintenant));
        await Recevoir(new Finance.Contracts.V1.BudgetDepasse(Guid.CreateVersion7(), "Fournitures", 500_000, 520_000, "XOF", CommunicationDeTest.Maintenant));
        await Recevoir(new Plateforme.Contracts.V1.AccesAssistanceAccorde(Guid.CreateVersion7(), Ecole, Guid.CreateVersion7(),
            CommunicationDeTest.Maintenant, new DateTimeOffset(2026, 10, 1, 17, 30, 0, TimeSpan.Zero)));

        var envois = _app.Fournisseur(Canal.Push).Envois;
        envois.ShouldAllBe(e => e.Destinataire.Utilisateur == directeur);
        envois.Select(e => e.Contenu).ShouldBe([
            "Crédits SMS de l'école presque épuisés : il en reste 40. Rechargez-les depuis l'espace direction.",
            "Facture PF-2026-0012 de la plateforme : 150 000 XOF, à régler avant le 15/11/2026.",
            "Facture de la plateforme en retard : reste 150 000 XOF. Réglez-la pour éviter la suspension du service.",
            "Budget « Fournitures » dépassé : 520 000 XOF engagés pour un plafond de 500 000 XOF.",
            "Le support de la plateforme a un accès temporaire aux données de l'école, jusqu'au 01/10/2026 18:30, pour traiter votre demande.",
        ]);
    }

    [Fact]
    public async Task Les_notifications_traitees_anciennes_sont_purgees()
    {
        Parent(aLApplication: true);
        await Recevoir(new Evaluation.Contracts.V1.BulletinPublie(Guid.CreateVersion7(), Eleve, Guid.CreateVersion7(), Guid.CreateVersion7(), 1325, 3, 40, CommunicationDeTest.Maintenant));
        _app.Utilisateur.DevientSysteme(Ecole);

        (await _app.Envoyer(new PurgerNotificationsCommand(_app.Horloge.GetUtcNow().AddMinutes(-1)))).Value.ShouldBe(0);
        (await _app.Envoyer(new PurgerNotificationsCommand(_app.Horloge.GetUtcNow().AddMinutes(1)))).Value.ShouldBe(1);
        _app.Service<NotificationsEnMemoire>().Tous.ShouldBeEmpty();
    }

    private Guid Parent(bool aLApplication, string? email = null)
    {
        var parent = Guid.CreateVersion7();
        var annuaire = _app.Service<AnnuaireEnMemoire>();
        annuaire.Contacts[parent] = new Contact(parent, aLApplication, "+22901970000" + annuaire.Contacts.Count, email);
        annuaire.ParentsParEleve.TryAdd(Eleve, []);
        annuaire.ParentsParEleve[Eleve].Add(parent);
        return parent;
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
        await _app.RemettreLesEnvois();
    }
}
