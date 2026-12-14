using System.Net;
using System.Text.Json;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Socle;
using BuildingBlocks.Tenancy;
using BuildingBlocks.Web.Webhooks;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;
using Finance.Domain.Depenses;
using Finance.Domain.Encaissement;
using Finance.Domain.Facturation;
using Finance.Domain.Recouvrement;
using Finance.Domain.Tarification;
using Finance.Infrastructure.Persistence;
using Finance.Tests.Api;
using Finance.Tests.Domain.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Scolarite.Contracts.V1;

namespace Finance.Tests.Infrastructure;

/// <summary>Dépôts, compteur de reçus, projections et lectures SQL sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = Temps.Au(2026, 9, 10);

    [Fact]
    public async Task Une_grille_et_un_echeancier_sont_relus_avec_leurs_lignes()
    {
        var ecole = NouvelleEcole();
        var grille = GrilleTarifaire.Creer(ecole, GrilleBuilder.Annee, "Sixieme").Value;
        grille.AjouterFrais(TypeFrais.Scolarite, "Scolarité", Money.FromXof(150_000), 3).IsSuccess.ShouldBeTrue();
        grille.AjouterReduction(TypeReduction.Fratrie, Pourcentage.Depuis(10).Value, [TypeFrais.Scolarite], rangMinimal: 2).IsSuccess.ShouldBeTrue();
        var echeancier = NouvelEcheancier(ecole, Guid.CreateVersion7(), Guid.CreateVersion7());
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IGrilleTarifaireRepository>().Add(grille);
            s.GetRequiredService<IEcheancierRepository>().Add(echeancier);
        });

        await using var scope = Scope(ecole);
        var grilleRelue = await scope.ServiceProvider.GetRequiredService<IGrilleTarifaireRepository>().BrouillonPourAsync(GrilleBuilder.Annee, "Sixieme", Ct);
        var echeancierRelu = await scope.ServiceProvider.GetRequiredService<IEcheancierRepository>().DeLInscriptionAsync(echeancier.Inscription, Ct);
        var depassees = await scope.ServiceProvider.GetRequiredService<IEcheancierRepository>().AvecEcheancesDepasseesAsync(new DateOnly(2026, 10, 1), Ct);

        grilleRelue!.Frais.ShouldHaveSingleItem().Montant.ShouldBe(Money.FromXof(150_000));
        grilleRelue.Reductions.ShouldHaveSingleItem().FraisConcernes.ShouldBe([TypeFrais.Scolarite]);
        echeancierRelu!.Echeances.Count.ShouldBe(echeancier.Echeances.Count);
        echeancierRelu.TotalDu.ShouldBe(echeancier.TotalDu);
        depassees.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Un_paiement_en_especes_donne_un_recu_verifiable_et_un_solde()
    {
        var ecole = NouvelleEcole();
        var eleve = Guid.CreateVersion7();
        var echeancier = NouvelEcheancier(ecole, eleve, Guid.CreateVersion7());
        var session = SessionDeCaisse.Ouvrir(ecole, PosteCaisse.Depuis("C1").Value, Guid.CreateVersion7(), Money.FromXof(10_000), false, _horloge).Value;
        Paiement paiement = null!;
        await using (var scope = Scope(ecole))
        {
            var numero = await scope.ServiceProvider.GetRequiredService<IGenerateurNumeroRecu>().ProchainAsync(session.Poste, 2026, Ct);
            paiement = Paiement.EncaisserEspeces(ecole, eleve, echeancier.Id, Money.FromXof(25_000), session.Id, numero, _horloge).Value;
            ImputeurPaiement.Imputer(paiement, echeancier, _horloge).IsSuccess.ShouldBeTrue();
            session.EnregistrerEncaissement(paiement.Id.Value, paiement.Montant, numero.Valeur).IsSuccess.ShouldBeTrue();
            scope.ServiceProvider.GetRequiredService<ICompteEleveRepository>().Add(CompteEleve.Ouvrir(ecole.Value, eleve, "2026-0001", _horloge.GetUtcNow(), "Afi Houngbédji"));
            scope.ServiceProvider.GetRequiredService<IEcheancierRepository>().Add(echeancier);
            scope.ServiceProvider.GetRequiredService<ISessionCaisseRepository>().Add(session);
            scope.ServiceProvider.GetRequiredService<IPaiementRepository>().Add(paiement);
            await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(ecole);
        var lecteur = lecture.ServiceProvider.GetRequiredService<ILecteurFinance>();
        var solde = await lecteur.SoldeEleveAsync(eleve, Ct);
        var journal = await lecteur.JournalDeCaisseAsync(session.Id.Value, Ct);
        var relu = await lecture.ServiceProvider.GetRequiredService<IPaiementRepository>().ParNumeroRecuAsync(paiement.Recu!.Numero.Valeur, Ct);

        relu!.Imputations.ShouldNotBeEmpty();
        solde!.Paye.ShouldBe(25_000);
        solde.Reste.ShouldBe(solde.TotalDu - 25_000);
        journal!.Encaisse.ShouldBe(25_000);
        journal.Lignes.ShouldHaveSingleItem().NumeroRecu.ShouldBe(paiement.Recu.Numero.Valeur);

        await using var anonyme = factory.Services.CreateAsyncScope();
        var verifie = await anonyme.ServiceProvider.GetRequiredService<ILecteurFinance>().RecuAsync(paiement.Recu.JetonVerification, Ct);
        verifie!.Montant.ShouldBe(25_000);
        verifie.Annule.ShouldBeFalse();
    }

    [Fact]
    public async Task Les_numeros_de_recu_se_suivent_par_poste()
    {
        var ecole = NouvelleEcole();
        await using var scope = Scope(ecole);
        var generateur = scope.ServiceProvider.GetRequiredService<IGenerateurNumeroRecu>();
        var c1 = PosteCaisse.Depuis("C1").Value;

        var premier = await generateur.ProchainAsync(c1, 2026, Ct);
        var second = await generateur.ProchainAsync(c1, 2026, Ct);
        var autrePoste = await generateur.ProchainAsync(PosteCaisse.Depuis("C2").Value, 2026, Ct);

        premier.ShouldBe(NumeroRecu.Generer(c1, 2026, 1));
        second.ShouldBe(NumeroRecu.Generer(c1, 2026, 2));
        autrePoste.ShouldBe(NumeroRecu.Generer(PosteCaisse.Depuis("C2").Value, 2026, 1));
    }

    [Fact]
    public async Task Deux_ecoles_emettent_le_meme_numero_de_recu()
    {
        foreach (var ecole in new[] { NouvelleEcole(), NouvelleEcole() })
        {
            var eleve = Guid.CreateVersion7();
            var echeancier = NouvelEcheancier(ecole, eleve, Guid.CreateVersion7());
            var session = SessionDeCaisse.Ouvrir(ecole, PosteCaisse.Depuis("P07").Value, Guid.CreateVersion7(), Money.FromXof(10_000), false, _horloge).Value;
            await using var scope = Scope(ecole);
            var numero = await scope.ServiceProvider.GetRequiredService<IGenerateurNumeroRecu>().ProchainAsync(session.Poste, 2026, Ct);
            var paiement = Paiement.EncaisserEspeces(ecole, eleve, echeancier.Id, Money.FromXof(5_000), session.Id, numero, _horloge).Value;
            ImputeurPaiement.Imputer(paiement, echeancier, _horloge).IsSuccess.ShouldBeTrue();
            scope.ServiceProvider.GetRequiredService<IEcheancierRepository>().Add(echeancier);
            scope.ServiceProvider.GetRequiredService<ISessionCaisseRepository>().Add(session);
            scope.ServiceProvider.GetRequiredService<IPaiementRepository>().Add(paiement);
            await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().SaveChangesAsync(Ct);
            numero.Valeur.ShouldBe(NumeroRecu.Generer(session.Poste, 2026, 1).Valeur);
        }
    }

    [Fact]
    public async Task Un_recu_s_annule_mais_ne_se_reecrit_pas()
    {
        var ecole = NouvelleEcole();
        var echeancier = NouvelEcheancier(ecole, Guid.CreateVersion7(), Guid.CreateVersion7());
        var paiement = Paiement.EncaisserEspeces(
            ecole, echeancier.Eleve, echeancier.Id, Money.FromXof(5_000), SessionDeCaisseId.Nouveau(), NumeroRecu.Generer(PosteCaisse.Depuis("C9").Value, 2026, Random.Shared.Next(1, 99999)), _horloge).Value;
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IPaiementRepository>().Add(paiement));

        await using (var scope = Scope(ecole))
        {
            var relu = await scope.ServiceProvider.GetRequiredService<IPaiementRepository>().GetAsync(paiement.Id, Ct);
            relu!.AnnulerRecu(MotifAnnulation.Depuis("Erreur de saisie du montant").Value, _horloge).IsSuccess.ShouldBeTrue();
            await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().SaveChangesAsync(Ct);
        }

        await using var autre = Scope(ecole);
        var db = autre.ServiceProvider.GetRequiredService<FinanceDbContext>();
        await Should.ThrowAsync<Microsoft.Data.SqlClient.SqlException>(() =>
            db.Database.ExecuteSqlAsync($"UPDATE recus SET numero = 'REECRIT' WHERE paiement_id = {paiement.Id.Value}", Ct));
    }

    [Fact]
    public async Task Une_reference_operateur_ne_s_enregistre_qu_une_fois()
    {
        var ecole = NouvelleEcole();
        var reference = ReferenceOperateur.Depuis($"MTN-{Guid.NewGuid():N}").Value;
        Paiement Confirme()
        {
            var p = Paiement.InitierMobileMoney(ecole, Guid.CreateVersion7(), EcheancierId.Nouveau(), Money.FromXof(1_000), Operateur.Mtn, NumeroMobileMoney.Depuis("0197000001").Value, _horloge).Value;
            p.ConfirmerMobileMoney(reference, NumeroRecu.Generer(PosteCaisse.MobileMoney, 2026, Random.Shared.Next(1, 999999)), _horloge).IsSuccess.ShouldBeTrue();
            return p;
        }

        await EnregistrerAsync(ecole, s => s.GetRequiredService<IPaiementRepository>().Add(Confirme()));

        await Should.ThrowAsync<DbUpdateException>(() => EnregistrerAsync(ecole, s => s.GetRequiredService<IPaiementRepository>().Add(Confirme())));
    }

    [Fact]
    public async Task Le_contexte_scolaire_vient_des_evenements_de_scolarite()
    {
        var ecole = NouvelleEcole();
        var annee = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        var aine = Guid.CreateVersion7();
        var cadet = Guid.CreateVersion7();
        var tuteur = Guid.CreateVersion7();
        var inscription = Guid.CreateVersion7();
        await ProjeterAsync(ecole, (IIntegrationEventHandler<ClasseCreee> h, IntegrationEventContext c) =>
            h.HandleAsync(new ClasseCreee(classe, annee, "Sixieme", null, "6e A", 40), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<AnneeScolaireOuverte> h, IntegrationEventContext c) =>
            h.HandleAsync(new AnneeScolaireOuverte(annee, "2026-2027", new DateOnly(2026, 9, 14), new DateOnly(2027, 7, 9), [new DateOnly(2027, 1, 4), new DateOnly(2026, 9, 14)]), c, Ct));
        foreach (var eleve in new[] { aine, cadet })
        {
            await ProjeterAsync(ecole, (IIntegrationEventHandler<TuteurRattache> h, IntegrationEventContext c) =>
                h.HandleAsync(new TuteurRattache(eleve, tuteur, "Mere", "Awa", "0197000003", _horloge.GetUtcNow()), c, Ct));
        }

        await ProjeterAsync(ecole, (IIntegrationEventHandler<EleveInscrit> h, IntegrationEventContext c) =>
            h.HandleAsync(new EleveInscrit(cadet, inscription, classe, annee, false, _horloge.GetUtcNow()), c, Ct));
        await EnregistrerAsync(ecole, s =>
        {
            var comptes = s.GetRequiredService<ICompteEleveRepository>();
            comptes.Add(CompteEleve.Ouvrir(ecole.Value, aine, "2026-0001", _horloge.GetUtcNow(), "Koffi Dossou"));
            comptes.Add(CompteEleve.Ouvrir(ecole.Value, cadet, "2026-0002", _horloge.GetUtcNow().AddMinutes(1), "Afi Dossou"));
            s.GetRequiredService<IEcheancierRepository>().Add(NouvelEcheancier(ecole, cadet, inscription, annee));
        });

        await using var scope = Scope(ecole);
        var contexte = scope.ServiceProvider.GetRequiredService<IContexteScolaire>();
        var situation = await contexte.PourAsync(cadet, classe, Ct);
        var tranches = await contexte.DatesTranchesAsync(annee, Ct);
        var impayes = await scope.ServiceProvider.GetRequiredService<ILecteurFinance>().ImpayesAsync(classe, new DateOnly(2027, 6, 1), Ct);

        situation!.Value.Niveau.ShouldBe("Sixieme");
        situation.Value.Situation.RangDansLaFratrie.ShouldBe(2);
        tranches.ShouldBe([new DateOnly(2026, 9, 28), new DateOnly(2027, 1, 18)]);
        var impaye = impayes.ShouldHaveSingleItem();
        impaye.Eleve.ShouldBe("Afi Dossou");
        impaye.Classe.ShouldBe("6e A");
    }

    [Fact]
    public async Task Un_eleve_reinscrit_compte_dans_les_impayes_de_sa_nouvelle_classe()
    {
        var ecole = NouvelleEcole();
        var annee = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var inscription = Guid.CreateVersion7();
        await ProjeterAsync(ecole, (IIntegrationEventHandler<ClasseCreee> h, IntegrationEventContext c) =>
            h.HandleAsync(new ClasseCreee(classe, annee, "Cinquieme", null, "5e A", 40), c, Ct));
        await ProjeterAsync(ecole, (IIntegrationEventHandler<EleveReinscrit> h, IntegrationEventContext c) =>
            h.HandleAsync(new EleveReinscrit(eleve, inscription, classe, annee, _horloge.GetUtcNow()), c, Ct));
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<ICompteEleveRepository>().Add(CompteEleve.Ouvrir(ecole.Value, eleve, "2025-0042", _horloge.GetUtcNow(), "Koffi Dossou"));
            s.GetRequiredService<IEcheancierRepository>().Add(NouvelEcheancier(ecole, eleve, inscription, annee));
        });

        await using var scope = Scope(ecole);
        var impayes = await scope.ServiceProvider.GetRequiredService<ILecteurFinance>().ImpayesAsync(classe, new DateOnly(2027, 6, 1), Ct);

        impayes.ShouldHaveSingleItem().Classe.ShouldBe("5e A");
    }

    [Fact]
    public async Task Les_listes_relisent_grilles_echeances_recus_session_ouverte_et_depenses()
    {
        var ecole = NouvelleEcole();
        var eleve = Guid.CreateVersion7();
        var caissier = Guid.CreateVersion7();
        var grille = GrilleTarifaire.Creer(ecole, GrilleBuilder.Annee, "Sixieme").Value;
        grille.AjouterFrais(TypeFrais.Scolarite, "Scolarité", Money.FromXof(150_000), 3).IsSuccess.ShouldBeTrue();
        grille.AjouterReduction(TypeReduction.Fratrie, Pourcentage.Depuis(10).Value, [TypeFrais.Scolarite], rangMinimal: 2).IsSuccess.ShouldBeTrue();
        var echeancier = NouvelEcheancier(ecole, eleve, Guid.CreateVersion7());
        var session = SessionDeCaisse.Ouvrir(ecole, PosteCaisse.Depuis("C2").Value, caissier, Money.FromXof(10_000), false, _horloge).Value;
        var depense = Depense.Enregistrer(ecole, CategorieDepense.Energie, "Facture d'électricité", Money.FromXof(40_000), new DateOnly(2026, 9, 5), null, null, _horloge).Value;
        await using (var scope = Scope(ecole))
        {
            var numero = await scope.ServiceProvider.GetRequiredService<IGenerateurNumeroRecu>().ProchainAsync(session.Poste, 2026, Ct);
            var paiement = Paiement.EncaisserEspeces(ecole, eleve, echeancier.Id, Money.FromXof(25_000), session.Id, numero, _horloge).Value;
            ImputeurPaiement.Imputer(paiement, echeancier, _horloge).IsSuccess.ShouldBeTrue();
            session.EnregistrerEncaissement(paiement.Id.Value, paiement.Montant, numero.Valeur).IsSuccess.ShouldBeTrue();
            scope.ServiceProvider.GetRequiredService<IGrilleTarifaireRepository>().Add(grille);
            scope.ServiceProvider.GetRequiredService<IEcheancierRepository>().Add(echeancier);
            scope.ServiceProvider.GetRequiredService<ISessionCaisseRepository>().Add(session);
            scope.ServiceProvider.GetRequiredService<IPaiementRepository>().Add(paiement);
            scope.ServiceProvider.GetRequiredService<IDepenseRepository>().Add(depense);
            await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(ecole);
        var lecteur = lecture.ServiceProvider.GetRequiredService<ILecteurFinance>();

        var grilleLue = (await lecteur.GrillesAsync(GrilleBuilder.Annee, Ct)).ShouldHaveSingleItem();
        grilleLue.Publiee.ShouldBeFalse();
        grilleLue.Frais.ShouldHaveSingleItem().NombreEcheances.ShouldBe(3);
        grilleLue.Reductions.ShouldHaveSingleItem().Taux.ShouldBe(10m);

        var echeances = await lecteur.EcheancesAsync(Ct);
        echeances.ShouldAllBe(e => e.EleveId == eleve && e.EcheancierId == echeancier.Id.Value);
        echeances.Sum(e => e.Paye).ShouldBe(25_000);

        var recu = (await lecteur.RecusAsync(new DateOnly(2026, 9, 1), null, Ct)).ShouldHaveSingleItem();
        (await lecteur.RecusAsync(null, recu.EleveId, Ct)).ShouldHaveSingleItem();
        (await lecteur.RecusAsync(null, Guid.CreateVersion7(), Ct)).ShouldBeEmpty();
        recu.Mode.ShouldBe("Especes");
        recu.Poste.ShouldBe("C2");
        recu.MotifAnnulation.ShouldBeNull();
        recu.Imputations.Sum(i => i.Montant).ShouldBe(25_000);
        (await lecteur.RecusAsync(new DateOnly(2026, 9, 11), null, Ct)).ShouldBeEmpty();

        var ouverte = await lecteur.SessionOuverteAsync(caissier, Ct);
        ouverte!.Encaisse.ShouldBe(25_000);
        (await lecteur.SessionOuverteAsync(Guid.CreateVersion7(), Ct)).ShouldBeNull();

        var depenseLue = (await lecteur.DepensesAsync(Ct)).ShouldHaveSingleItem();
        depenseLue.Categorie.ShouldBe("Energie");
        depenseLue.Montant.ShouldBe(40_000);
    }

    [Fact]
    public async Task Le_webhook_confirme_le_paiement_sans_ecole_courante()
    {
        const string Secret = "secret-de-test-confirmation";
        var ecole = NouvelleEcole();
        var echeancier = NouvelEcheancier(ecole, Guid.CreateVersion7(), Guid.CreateVersion7());
        var paiement = Paiement.InitierMobileMoney(ecole, echeancier.Eleve, echeancier.Id, Money.FromXof(5_000), Operateur.Mtn, NumeroMobileMoney.Depuis("0197000001").Value, _horloge).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IEcheancierRepository>().Add(echeancier);
            s.GetRequiredService<IPaiementRepository>().Add(paiement);
        });
        using var hote = factory.WithWebHostBuilder(b => b.UseSetting("Webhooks:MobileMoney:Mtn:Secret", Secret));
        var corps = JsonSerializer.SerializeToUtf8Bytes(new { paiementId = paiement.Id.Value, reussi = true, referenceOperateur = $"MTN-{Guid.NewGuid():N}" });
        var requete = new HttpRequestMessage(HttpMethod.Post, "/api/finance/v1/webhooks/mobile-money/mtn") { Content = new ByteArrayContent(corps) };
        requete.Content.Headers.ContentType = new("application/json");
        requete.Headers.Add("X-Signature", SignatureWebhook.Calculer(Secret, corps));

        (await hote.CreateClient().SendAsync(requete, Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);

        // Traitement différé : l'école du paiement est retrouvée malgré la sécurité par ligne.
        var statut = StatutPaiement.Initie;
        for (var essai = 0; essai < 40 && statut == StatutPaiement.Initie; essai++)
        {
            await Task.Delay(250, Ct);
            await using var scope = Scope(ecole);
            statut = (await scope.ServiceProvider.GetRequiredService<IPaiementRepository>().GetAsync(paiement.Id, Ct))!.Statut;
        }

        statut.ShouldBe(StatutPaiement.Confirme);
    }

    [Fact]
    public async Task Les_relances_se_relisent_avec_le_reste_en_retard_et_l_historique()
    {
        var ecole = NouvelleEcole();
        var eleve = Guid.CreateVersion7();
        var echeancier = NouvelEcheancier(ecole, eleve, Guid.CreateVersion7());
        var octobre = Temps.Au(2026, 10, 20);
        echeancier.MarquerLesRetards(octobre).ShouldBeGreaterThan(0);
        var dossier = DossierRelance.Ouvrir(ecole, echeancier.Id, eleve, echeancier.EnRetardDepuis!.Value, octobre);
        dossier.NoterAppel(ResultatAppel.Joint, "Paiera vendredi", new DateOnly(2026, 10, 30), Guid.CreateVersion7(), octobre).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<ICompteEleveRepository>().Add(CompteEleve.Ouvrir(ecole.Value, eleve, "2026-0007", _horloge.GetUtcNow(), "Awa Sossa"));
            s.GetRequiredService<IEcheancierRepository>().Add(echeancier);
            s.GetRequiredService<IDossierRelanceRepository>().Add(dossier);
        });

        await using var scope = Scope(ecole);
        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurFinance>();
        var relance = (await lecteur.RelancesAsync(Ct)).ShouldHaveSingleItem();
        relance.Eleve.ShouldBe("Awa Sossa");
        relance.Reste.ShouldBe(echeancier.ResteEnRetard.Amount);
        relance.Palier.ShouldBe("Rappel");
        relance.PromesseJusquau.ShouldBe(new DateOnly(2026, 10, 30));
        relance.DerniereAction.ShouldBe("Appel");
        relance.DernierResultat.ShouldBe("Joint");
        var historique = await lecteur.HistoriqueRelancesAsync(eleve, Ct);
        historique.Select(a => a.Type).ShouldBe(["Appel", "SmsAutomatique"]);
        historique[0].Note.ShouldBe("Paiera vendredi");
        (await scope.ServiceProvider.GetRequiredService<IEcheancierRepository>().AvecRetardsAsync(Ct)).ShouldHaveSingleItem().Id.ShouldBe(echeancier.Id);
        (await scope.ServiceProvider.GetRequiredService<IDossierRelanceRepository>().OuvertsAsync(Ct)).ShouldHaveSingleItem().Actions.Count.ShouldBe(2);
    }

    private Echeancier NouvelEcheancier(EcoleId ecole, Guid eleve, Guid inscription, Guid? annee = null)
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(avecReductions: false), GrilleBuilder.Aine);
        return Finance.Domain.Facturation.Echeancier.Generer(ecole, eleve, annee ?? GrilleBuilder.Annee, inscription, frais, GrilleBuilder.DatesTranches, _horloge).Value;
    }

    [Fact]
    public async Task Un_paiement_mobile_money_sans_confirmation_est_retrouve_et_son_ecole_est_active()
    {
        var ecole = NouvelleEcole();
        var echeancier = NouvelEcheancier(ecole, Guid.CreateVersion7(), Guid.CreateVersion7());
        var paiement = Paiement.InitierMobileMoney(ecole, echeancier.Eleve, echeancier.Id, Money.FromXof(25_000), Operateur.Mtn, NumeroMobileMoney.Depuis("0197000001").Value, _horloge).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IEcheancierRepository>().Add(echeancier);
            s.GetRequiredService<IPaiementRepository>().Add(paiement);
            s.GetRequiredService<IIntegrationEventPublisher>().Publish(Finance.Application.IntegrationEvents.FinanceEvenements.EcheancierCree, echeancier.Id.Value.ToString(), new { Test = true });
        });

        await using var scope = Scope(ecole);
        var paiements = scope.ServiceProvider.GetRequiredService<IPaiementRepository>();
        (await paiements.MobileMoneyEnAttenteAsync(_horloge.GetUtcNow(), Ct)).ShouldBeEmpty();
        (await paiements.MobileMoneyEnAttenteAsync(_horloge.GetUtcNow().AddDays(1), Ct)).ShouldHaveSingleItem().Id.ShouldBe(paiement.Id);

        // Table ecoles_actives alimentée par déclencheur sur l'outbox, lue par les tâches planifiées sans RLS.
        (await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().EcolesActivesAsync(Ct)).ShouldContain(ecole.Value);
    }

    private static EcoleId NouvelleEcole() => new(Guid.CreateVersion7());

    private async Task ProjeterAsync<THandler>(EcoleId ecole, Func<THandler, IntegrationEventContext, Task> traiter)
        where THandler : notnull
    {
        await using var scope = Scope(ecole);
        var contexte = new IntegrationEventContext(Guid.NewGuid(), "test", 1, DateTime.UtcNow, ecole.Value, "test", "test");
        await traiter(scope.ServiceProvider.GetRequiredService<THandler>(), contexte);
        await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().SaveChangesAsync(Ct);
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
        await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().SaveChangesAsync(Ct);
    }
}
