using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain;
using BuildingBlocks.Tenancy;
using Communication.Application.Abstractions;
using Communication.Application.Messagerie.Queries.RechercherParents;
using Communication.Domain.Annonces;
using Communication.Domain.Messagerie;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;
using Communication.Infrastructure.Envois;
using Communication.Infrastructure.Persistence;
using Communication.Tests.Api;
using Identite.Contracts.V1;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Scolarite.Contracts.V1;

namespace Communication.Tests.Infrastructure;

/// <summary>Dépôts, lecteur SQL et annuaire des contacts sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = new(new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Les_notifications_se_lisent_avec_le_canal_utilise()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var parent = Guid.CreateVersion7();
        var notification = Notification.Creer(ecole, Destinataire.Depuis(parent, true, "0197000001", null).Value, EvenementDeclencheur.AbsenceSignalee, "Absence ce matin", _horloge).Value;
        notification.EnregistrerEchec(Canal.Push, "jeton expiré", _horloge).IsSuccess.ShouldBeTrue();
        notification.EnregistrerSucces(Canal.Sms, _horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<INotificationRepository>().Add(notification));

        await using var scope = Scope(ecole);
        var page = await scope.ServiceProvider.GetRequiredService<ILecteurCommunication>().NotificationsAsync(parent, null, new Pagination(), Ct);
        var vide = await scope.ServiceProvider.GetRequiredService<ILecteurCommunication>().NotificationsAsync(parent, _horloge.GetUtcNow(), new Pagination(), Ct);

        var ligne = page.Elements.ShouldHaveSingleItem();
        ligne.Canal.ShouldBe("Sms");
        ligne.Statut.ShouldBe(nameof(StatutNotification.Envoyee));
        vide.Total.ShouldBe(0);
    }

    [Fact]
    public async Task Une_conversation_compte_les_messages_non_lus()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var enseignant = Guid.CreateVersion7();
        var parent = Guid.CreateVersion7();
        var conversation = Conversation.Ouvrir(ecole, "Devoirs", enseignant, [parent], "Bonjour", _horloge).Value;
        _horloge.Advance(TimeSpan.FromMinutes(1));
        conversation.Envoyer(enseignant, "Pensez au cahier", _horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IConversationRepository>().Add(conversation));

        await using var scope = Scope(ecole);
        var page = await scope.ServiceProvider.GetRequiredService<ILecteurCommunication>().ConversationsAsync(parent, new Pagination(), Ct);
        var relue = await scope.ServiceProvider.GetRequiredService<IConversationRepository>().GetAsync(conversation.Id, Ct);

        var ligne = page.Elements.ShouldHaveSingleItem();
        ligne.NonLus.ShouldBe(2);
        ligne.DernierMessage.ShouldBe("Pensez au cahier");
        relue!.Participants.Count.ShouldBe(2);
        relue.Messages.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Une_annonce_et_un_modele_gardent_leur_cible_et_leur_texte()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var classes = new[] { Guid.CreateVersion7(), Guid.CreateVersion7() };
        var annonce = Annonce.Rediger(ecole, Guid.CreateVersion7(), "Sortie au musée", "Départ 8h", CibleAnnonce.Depuis(TypeCible.Classes, classes).Value).Value;
        var modele = ModeleMessage.Creer(ecole, EvenementDeclencheur.AbsenceSignalee, Langue.Francais, ContenuModele.Depuis("{eleve} est absent le {date}.").Value);
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IAnnonceRepository>().Add(annonce);
            s.GetRequiredService<IModeleMessageRepository>().Add(modele);
        });

        await using var scope = Scope(ecole);
        var db = scope.ServiceProvider.GetRequiredService<CommunicationDbContext>();
        var relue = await db.Set<Annonce>().SingleAsync(a => a.Id == annonce.Id, Ct);
        var modeleRelu = await scope.ServiceProvider.GetRequiredService<IModeleMessageRepository>().PourAsync(EvenementDeclencheur.AbsenceSignalee, Langue.Francais, Ct);

        relue.Cible.ShouldBe(annonce.Cible);
        modeleRelu!.Contenu.ShouldBe(modele.Contenu);
        (await scope.ServiceProvider.GetRequiredService<ILecteurCommunication>().AnnoncesAsync(Ct)).ShouldBeEmpty(); // brouillon

        relue.Publier(_horloge).IsSuccess.ShouldBeTrue();
        await db.SaveChangesAsync(Ct);
        var lue = (await scope.ServiceProvider.GetRequiredService<ILecteurCommunication>().AnnoncesAsync(Ct)).ShouldHaveSingleItem();
        lue.Cible.ShouldBe("Classes");
        lue.Classes.ShouldBe(classes, ignoreOrder: true);
        (await scope.ServiceProvider.GetRequiredService<ILecteurCommunication>().RendezVousAsync(null, Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task L_annuaire_suit_les_tuteurs_les_comptes_et_les_classes()
    {
        var ecole = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var tuteur = Guid.CreateVersion7();
        var compte = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        await ProjeterAsync(Guid.Empty, (IIntegrationEventHandler<UtilisateurCree> h, IntegrationEventContext c) =>
            h.HandleAsync(new UtilisateurCree(compte, "TelephoneOtp", _horloge.GetUtcNow(), "0197000002", "parent@exemple.bj"), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<EleveCree> h, IntegrationEventContext c) =>
            h.HandleAsync(new EleveCree(eleve, Guid.CreateVersion7(), "2026-0001", _horloge.GetUtcNow(), "Houngbédji", "Afi"), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<TuteurRattache> h, IntegrationEventContext c) =>
            h.HandleAsync(new TuteurRattache(eleve, tuteur, "Pere", "Koffi Houngbédji", "0197000002", _horloge.GetUtcNow()), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<EleveInscrit> h, IntegrationEventContext c) =>
            h.HandleAsync(new EleveInscrit(eleve, Guid.CreateVersion7(), classe, Guid.CreateVersion7(), false, _horloge.GetUtcNow()), c, Ct));

        await using (var avant = Scope(new EcoleId(ecole)))
        {
            var sansCompte = (await avant.ServiceProvider.GetRequiredService<IAnnuaireContacts>().ParentsDeLEleveAsync(eleve, Ct)).ShouldHaveSingleItem();
            sansCompte.ShouldBe(new Contact(tuteur, false, "0197000002", null));
        }

        await ProjeterAsync(ecole, (IIntegrationEventHandler<CompteTuteurLie> h, IntegrationEventContext c) =>
            h.HandleAsync(new CompteTuteurLie(tuteur, compte, ecole, _horloge.GetUtcNow()), c, Ct));

        await using var scope = Scope(new EcoleId(ecole));
        var annuaire = scope.ServiceProvider.GetRequiredService<IAnnuaireContacts>();
        (await annuaire.ParentsDeLaClasseAsync(classe, Ct)).ShouldHaveSingleItem().ShouldBe(new Contact(compte, true, "0197000002", "parent@exemple.bj"));
        (await annuaire.NomEleveAsync(eleve, Ct)).ShouldBe("Afi Houngbédji");
        (await annuaire.ContactAsync(compte, Ct))!.Email.ShouldBe("parent@exemple.bj");
        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurCommunication>();
        (await lecteur.ClassesDesElevesAsync([eleve, Guid.CreateVersion7()], Ct)).ShouldHaveSingleItem().ShouldBe(classe);
        (await lecteur.ClassesDesElevesAsync([], Ct)).ShouldBeEmpty();
        (await lecteur.ParentsAsync("houngb", Ct)).ShouldHaveSingleItem().ShouldBe(new ParentDestinataireDto(compte, "Koffi Houngbédji", eleve, "Afi Houngbédji"));
        (await lecteur.ParentsAsync("inconnu", Ct)).ShouldBeEmpty();

        // Réinscription l'année suivante : les parents suivent l'élève dans sa nouvelle classe.
        var nouvelle = Guid.CreateVersion7();
        await ProjeterAsync(ecole, (IIntegrationEventHandler<EleveReinscrit> h, IntegrationEventContext c) =>
            h.HandleAsync(new EleveReinscrit(eleve, Guid.CreateVersion7(), nouvelle, Guid.CreateVersion7(), _horloge.GetUtcNow()), c, Ct));
        await using var apres = Scope(new EcoleId(ecole));
        (await apres.ServiceProvider.GetRequiredService<IAnnuaireContacts>().ParentsDeLaClasseAsync(nouvelle, Ct)).ShouldHaveSingleItem().Utilisateur.ShouldBe(compte);

        await using var autre = Scope(new EcoleId(Guid.CreateVersion7()));
        (await autre.ServiceProvider.GetRequiredService<IAnnuaireContacts>().ParentsDeLEleveAsync(eleve, Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task La_direction_de_l_ecole_suit_les_roles_attribues_et_retires()
    {
        var ecole = Guid.CreateVersion7();
        var (directeur, enseignant) = (Guid.CreateVersion7(), Guid.CreateVersion7());
        var attribution = Guid.CreateVersion7();
        await ProjeterAsync(Guid.Empty, (IIntegrationEventHandler<UtilisateurCree> h, IntegrationEventContext c) =>
            h.HandleAsync(new UtilisateurCree(directeur, "TelephoneOtp", _horloge.GetUtcNow(), "0197000009", null), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<RoleAttribue> h, IntegrationEventContext c) =>
            h.HandleAsync(new RoleAttribue(directeur, attribution, "directeur", ecole, null, _horloge.GetUtcNow()), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<RoleAttribue> h, IntegrationEventContext c) =>
            h.HandleAsync(new RoleAttribue(directeur, attribution, "directeur", ecole, null, _horloge.GetUtcNow()), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<RoleAttribue> h, IntegrationEventContext c) =>
            h.HandleAsync(new RoleAttribue(enseignant, Guid.CreateVersion7(), "enseignant", ecole, null, _horloge.GetUtcNow()), c, Ct));

        await using (var scope = Scope(new EcoleId(ecole)))
        {
            (await scope.ServiceProvider.GetRequiredService<IAnnuaireContacts>().DirectionAsync(Ct))
                .ShouldHaveSingleItem().ShouldBe(new Contact(directeur, true, "0197000009", null));
        }

        await using (var autre = Scope(new EcoleId(Guid.CreateVersion7())))
        {
            (await autre.ServiceProvider.GetRequiredService<IAnnuaireContacts>().DirectionAsync(Ct)).ShouldBeEmpty();
        }

        await ProjeterAsync(ecole, (IIntegrationEventHandler<RoleRetire> h, IntegrationEventContext c) =>
            h.HandleAsync(new RoleRetire(directeur, attribution, "directeur", ecole, _horloge.GetUtcNow()), c, Ct));
        await using var apres = Scope(new EcoleId(ecole));
        (await apres.ServiceProvider.GetRequiredService<IAnnuaireContacts>().DirectionAsync(Ct)).ShouldBeEmpty();
    }

    private async Task ProjeterAsync<THandler>(Guid tenant, Func<THandler, IntegrationEventContext, Task> traiter)
        where THandler : notnull
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(tenant);
        var contexte = new IntegrationEventContext(Guid.NewGuid(), "test", 1, DateTime.UtcNow, tenant, "test", "test");
        await traiter(scope.ServiceProvider.GetRequiredService<THandler>(), contexte);
        await scope.ServiceProvider.GetRequiredService<CommunicationDbContext>().SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task La_file_d_envoi_remet_les_otp_en_premier_hors_transaction_et_se_vide()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var bulletin = Notification.Creer(ecole, Destinataire.Depuis(Guid.CreateVersion7(), true, null, null).Value, EvenementDeclencheur.BulletinPublie, "Bulletin disponible.", TimeProvider.System).Value;
        var otp = Notification.Creer(ecole, Destinataire.Depuis(Guid.CreateVersion7(), false, "+2290197000042", null).Value, EvenementDeclencheur.CodeOtp, "Votre code : 123456", TimeProvider.System).Value;
        await EnregistrerAsync(ecole, s =>
        {
            var file = s.GetRequiredService<IFileEnvois>();
            s.GetRequiredService<INotificationRepository>().Add(bulletin);
            file.Planifier(bulletin);
            s.GetRequiredService<INotificationRepository>().Add(otp);
            file.Planifier(otp);
        });

        // Réservation par priorité : l'OTP d'abord, puis le reste ; une ligne réservée n'est pas reprise.
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            (await scope.ServiceProvider.GetRequiredService<FileEnvoisSql>().ReserverAsync(1, Ct)).ShouldHaveSingleItem().NotificationId.ShouldBe(otp.Id.Value);
        }

        var travailleur = factory.Services.GetRequiredService<TravailleurEnvois>();
        (await travailleur.TraiterUnLotAsync(Ct)).ShouldBe(1);
        (await travailleur.TraiterUnLotAsync(Ct)).ShouldBe(0);

        await using var lecture = Scope(ecole);
        (await lecture.ServiceProvider.GetRequiredService<INotificationRepository>().GetAsync(bulletin.Id, Ct))!.Statut.ShouldBe(StatutNotification.Envoyee);
        (await lecture.ServiceProvider.GetRequiredService<CommunicationDbContext>().Set<EnvoiPlanifie>().Select(e => e.NotificationId).ToListAsync(Ct))
            .ShouldBe([otp.Id.Value]);
    }

    private AsyncServiceScope Scope(EcoleId ecole)
    {
        var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(ecole.Value);
        return scope;
    }

    private async Task EnregistrerAsync(EcoleId ecole, Action<IServiceProvider> ajouter)
    {
        await using var scope = Scope(ecole);
        ajouter(scope.ServiceProvider);
        await scope.ServiceProvider.GetRequiredService<CommunicationDbContext>().SaveChangesAsync(Ct);
    }
}
