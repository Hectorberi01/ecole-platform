using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Identite.Contracts.V1;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BuildingBlocks.Application.Messaging;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Mobilite.Commands.AccueillirEleveTransfere;
using Scolarite.Application.Mobilite.Commands.CloturerTransfert;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Mobilite;
using Scolarite.Domain.Referentiel;
using Scolarite.Infrastructure.Persistence;
using Scolarite.Tests.Api;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Infrastructure;

/// <summary>Schémas ecole et global, dépôts et lecteur SQL sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly Microsoft.Extensions.Time.Testing.FakeTimeProvider Horloge = Temps.Au(2026, 9, 1);

    [Fact]
    public async Task Un_eleve_inscrit_est_relu_et_liste_dans_son_ecole_seulement()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var annee = new AnneeScolaireBuilder().DeLEcole(ecole).Construire();
        var classe = new ClasseBuilder().DeLAnnee(annee).Construire();
        var tuteur = Tuteur.Creer(ecole, "Houngbédji", "Koffi", TuteurBuilder.Telephone("0197123456")).Value;
        var identite = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), null, Horloge);
        var eleve = Eleve.Creer(ecole, identite.Id, Matricule.Generer(2026, 1), EleveBuilder.EtatCivilParDefaut(), Horloge).Value;
        eleve.RattacherTuteur(tuteur.Id, LienFamilial.Pere, Horloge).IsSuccess.ShouldBeTrue();
        eleve.AjouterPiece("Acte de naissance", "pieces/acte.pdf", Horloge).IsSuccess.ShouldBeTrue();
        var inscription = Inscription.Demander(ecole, eleve.Id, annee.Id, classe.Id, TypeInscription.Nouvelle, Horloge).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IAnneeScolaireRepository>().Add(annee);
            s.GetRequiredService<IClasseRepository>().Add(classe);
            s.GetRequiredService<ITuteurRepository>().Add(tuteur);
            s.GetRequiredService<IIdentiteEleveRepository>().Add(identite);
            s.GetRequiredService<IEleveRepository>().Add(eleve);
            s.GetRequiredService<IInscriptionRepository>().Add(inscription);
        });

        await using var scope = Scope(ecole);
        var relu = await scope.ServiceProvider.GetRequiredService<IEleveRepository>().GetAsync(eleve.Id, Ct);
        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurScolarite>();
        var page = await lecteur.RechercherElevesAsync("afiavi", classe.Id.Value, null, new Pagination(), Ct);
        var fiche = await lecteur.FicheEleveAsync(eleve.Id.Value, Ct);
        var classes = await lecteur.ClassesAsync(annee.Id.Value, Ct);
        var annees = await lecteur.AnneesScolairesAsync(Ct);

        relu!.EtatCivil.ShouldBe(eleve.EtatCivil);
        relu.Tuteurs.Single().Id.ShouldBe(tuteur.Id);
        relu.Pieces.ShouldHaveSingleItem();
        (await scope.ServiceProvider.GetRequiredService<IAnneeScolaireRepository>().GetAsync(annee.Id, Ct))!.Periodes.Count.ShouldBe(3);
        var resume = page.Elements.ShouldHaveSingleItem();
        resume.Classe.ShouldBe("6e A");
        resume.ClasseId.ShouldBe(classe.Id.Value);
        resume.IdentifiantPlateforme.ShouldBe(identite.Identifiant.Valeur);
        resume.DateNaissance.ShouldBe(eleve.EtatCivil.DateNaissance);
        fiche!.Tuteurs.ShouldHaveSingleItem().Lien.ShouldBe("Pere");
        fiche.IdentifiantPlateforme.ShouldBe(identite.Identifiant.Valeur);
        classes.ShouldHaveSingleItem().Effectif.ShouldBe(1);
        var anneeLue = annees.ShouldHaveSingleItem();
        anneeLue.Id.ShouldBe(annee.Id.Value);
        anneeLue.Periodes.Select(p => p.Numero).ShouldBe([1, 2, 3]);
        anneeLue.Periodes.Select(p => p.Id).ShouldBe(annee.Periodes.OrderBy(p => p.Numero).Select(p => p.Id.Value));
        (await scope.ServiceProvider.GetRequiredService<IInscriptionRepository>().EffectifEnCoursAsync(classe.Id, Ct)).ShouldBe(1);

        await using var autreEcole = Scope(new EcoleId(Guid.CreateVersion7()));
        (await autreEcole.ServiceProvider.GetRequiredService<IEleveRepository>().GetAsync(eleve.Id, Ct)).ShouldBeNull();
    }

    [Fact]
    public async Task Une_seule_inscription_non_annulee_par_eleve_et_par_annee()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var eleve = EleveId.Nouveau();
        var annee = AnneeScolaireId.Nouveau();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IInscriptionRepository>().Add(
            Inscription.Demander(ecole, eleve, annee, ClasseId.Nouveau(), TypeInscription.Nouvelle, Horloge).Value));

        await Should.ThrowAsync<DbUpdateException>(() => EnregistrerAsync(ecole, s => s.GetRequiredService<IInscriptionRepository>().Add(
            Inscription.Demander(ecole, eleve, annee, ClasseId.Nouveau(), TypeInscription.Nouvelle, Horloge).Value)));
    }

    [Fact]
    public async Task Les_matricules_se_suivent_par_ecole_et_par_annee()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        await using var scope = Scope(ecole);
        var generateur = scope.ServiceProvider.GetRequiredService<IMatriculeGenerator>();

        var premier = await generateur.NextAsync(ecole, 2026, Ct);
        var second = await generateur.NextAsync(ecole, 2026, Ct);

        premier.ShouldBe(Matricule.Generer(2026, 1));
        second.ShouldBe(Matricule.Generer(2026, 2));
    }

    [Fact]
    public async Task Une_identite_se_retrouve_par_son_empreinte_depuis_toute_ecole()
    {
        var empreinte = EmpreinteDedoublonnage.Calculer("Dossou", $"Jean {Guid.NewGuid():N}", new DateOnly(2013, 1, 2), TuteurBuilder.Telephone("0197000009"));
        var identite = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), empreinte, Horloge);
        await EnregistrerAsync(new EcoleId(Guid.CreateVersion7()), s => s.GetRequiredService<IIdentiteEleveRepository>().Add(identite));

        await using var scope = Scope(new EcoleId(Guid.CreateVersion7()));
        var trouvees = await scope.ServiceProvider.GetRequiredService<IIdentiteEleveRepository>().ParEmpreinteAsync(empreinte, Ct);

        trouvees.ShouldHaveSingleItem().Id.ShouldBe(identite.Id);
    }

    [Fact]
    public async Task Un_transfert_est_visible_des_deux_ecoles_et_journalise()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.Consenti).Construire();
        await EnregistrerAsync(Ecoles.LesEtoiles, s => s.GetRequiredService<IDemandeTransfertRepository>().Add(demande));

        await using (var accueil = Scope(Ecoles.Autre))
        {
            var vue = await accueil.ServiceProvider.GetRequiredService<IDemandeTransfertRepository>().GetAsync(demande.Id, Ct);
            vue!.Accepter(ClasseId.Nouveau(), 3, Horloge).IsSuccess.ShouldBeTrue();
            await accueil.ServiceProvider.GetRequiredService<ScolariteDbContext>().SaveChangesAsync(Ct);
        }

        await using var tiers = Scope(new EcoleId(Guid.CreateVersion7()));
        (await tiers.ServiceProvider.GetRequiredService<IDemandeTransfertRepository>().GetAsync(demande.Id, Ct)).ShouldBeNull();
        var journal = await tiers.ServiceProvider.GetRequiredService<ScolariteDbContext>()
            .ListeAsync<string>("SELECT statut FROM global.journal_transferts WHERE demande_id = @id ORDER BY id", new { id = demande.Id.Value }, Ct);
        journal.ShouldBe(["Consenti", "Accepte"]);
    }

    [Fact]
    public async Task L_annuaire_est_alimente_par_les_ecoles_d_identite()
    {
        var groupe = Guid.CreateVersion7();
        var une = new EcoleId(Guid.CreateVersion7());
        var autre = new EcoleId(Guid.CreateVersion7());
        await using (var scope = Scope(une))
        {
            var projection = scope.ServiceProvider.GetServices<BuildingBlocks.Application.Abstractions.IIntegrationEventHandler<EcoleCreee>>().Single();
            var contexte = new BuildingBlocks.Application.Abstractions.IntegrationEventContext(Guid.NewGuid(), "t", 1, DateTime.UtcNow, une.Value, "identite", "test");
            await projection.HandleAsync(new EcoleCreee(une.Value, groupe, "Les Étoiles", "Trimestre", Horloge.GetUtcNow()), contexte, Ct);
            await projection.HandleAsync(new EcoleCreee(autre.Value, groupe, "Les Lumières", "Trimestre", Horloge.GetUtcNow()), contexte, Ct);
            await scope.ServiceProvider.GetRequiredService<ScolariteDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(une);
        var annuaire = lecture.ServiceProvider.GetRequiredService<IAnnuaireEcoles>();
        (await annuaire.ExisteAsync(autre, Ct)).ShouldBeTrue();
        (await annuaire.MemeGroupeAsync(une, autre, Ct)).ShouldBeTrue();
        (await annuaire.MemeGroupeAsync(une, new EcoleId(Guid.CreateVersion7()), Ct)).ShouldBeFalse();
    }

    [Fact]
    public async Task Le_transfert_se_termine_en_deux_etapes_chacune_dans_son_ecole()
    {
        var origine = new EcoleId(Guid.CreateVersion7());
        var accueil = new EcoleId(Guid.CreateVersion7());
        var anneeOrigine = new AnneeScolaireBuilder().DeLEcole(origine).Construire();
        var classeOrigine = new ClasseBuilder().DeLAnnee(anneeOrigine).Construire();
        var anneeAccueil = new AnneeScolaireBuilder().DeLEcole(accueil).Construire();
        var classeAccueil = new ClasseBuilder().DeLAnnee(anneeAccueil).Construire();
        var identite = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), null, Horloge);
        var eleve = Eleve.Creer(origine, identite.Id, Matricule.Generer(2026, 7), EleveBuilder.EtatCivilParDefaut(), Horloge).Value;
        identite.EnregistrerArrivee(origine, eleve.Id, new DateOnly(2026, 9, 1)).IsSuccess.ShouldBeTrue();
        var inscription = Inscription.Demander(origine, eleve.Id, anneeOrigine.Id, classeOrigine.Id, TypeInscription.Nouvelle, Horloge).Value;
        inscription.Valider(Horloge).IsSuccess.ShouldBeTrue();
        var demande = DemandeTransfert.Demander(identite.Id, origine, eleve.Id, accueil, memeGroupe: false, Horloge).Value;
        demande.Consentir(Horloge).IsSuccess.ShouldBeTrue();
        demande.Accepter(classeAccueil.Id, 3, Horloge).IsSuccess.ShouldBeTrue();
        demande.Liberer(Horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(accueil, s =>
        {
            s.GetRequiredService<IAnneeScolaireRepository>().Add(anneeAccueil);
            s.GetRequiredService<IClasseRepository>().Add(classeAccueil);
        });
        await EnregistrerAsync(origine, s =>
        {
            s.GetRequiredService<IAnneeScolaireRepository>().Add(anneeOrigine);
            s.GetRequiredService<IClasseRepository>().Add(classeOrigine);
            s.GetRequiredService<IIdentiteEleveRepository>().Add(identite);
            s.GetRequiredService<IEleveRepository>().Add(eleve);
            s.GetRequiredService<IInscriptionRepository>().Add(inscription);
            s.GetRequiredService<IDemandeTransfertRepository>().Add(demande);
        });

        // Étape de l'origine (EleveLibere), puis de l'accueil (DossierTransfere) : chacune avec son propre tenant.
        await using (var scope = Scope(origine))
        {
            (await scope.ServiceProvider.GetRequiredService<ISender>().Send(new CloturerTransfertCommand(demande.Id.Value), Ct)).Error.ShouldBe(BuildingBlocks.Domain.Results.Error.None);
        }

        await using (var scope = Scope(accueil))
        {
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            (await sender.Send(new AccueillirEleveTransfereCommand(demande.Id.Value), Ct)).Error.ShouldBe(BuildingBlocks.Domain.Results.Error.None);
        }

        await using (var scope = Scope(accueil))
        {
            (await scope.ServiceProvider.GetRequiredService<ISender>().Send(new AccueillirEleveTransfereCommand(demande.Id.Value), Ct)).IsSuccess.ShouldBeTrue();
            var db = scope.ServiceProvider.GetRequiredService<ScolariteDbContext>();
            var accueilli = await db.Set<Eleve>().SingleAsync(e => e.IdentiteEleveId == identite.Id, Ct);
            accueilli.EtatCivil.ShouldBe(eleve.EtatCivil);
            (await db.Set<Inscription>().SingleAsync(i => i.EleveId == accueilli.Id, Ct)).ClasseId.ShouldBe(classeAccueil.Id);
            (await scope.ServiceProvider.GetRequiredService<IDemandeTransfertRepository>().GetAsync(demande.Id, Ct))!.Statut.ShouldBe(StatutTransfert.Accueilli);
        }

        await using var lectureOrigine = Scope(origine);
        (await lectureOrigine.ServiceProvider.GetRequiredService<IInscriptionRepository>().GetAsync(inscription.Id, Ct))!.Statut.ShouldBe(StatutInscription.Transferee);
    }

    [Fact]
    public async Task L_effectif_facturable_exclut_les_demandes_et_les_departs_par_transfert()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var annee = new AnneeScolaireBuilder().DeLEcole(ecole).Construire();
        var classe = new ClasseBuilder().DeLAnnee(annee).Construire();
        var eleves = Enumerable.Range(1, 3).Select(n =>
        {
            var identite = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), null, Horloge);
            return (identite, Eleve.Creer(ecole, identite.Id, Matricule.Generer(2026, n), EleveBuilder.EtatCivilParDefaut(), Horloge).Value);
        }).ToList();
        var inscriptions = eleves.Select(e => Inscription.Demander(ecole, e.Item2.Id, annee.Id, classe.Id, TypeInscription.Nouvelle, Horloge).Value).ToList();
        inscriptions[0].Valider(Horloge).IsSuccess.ShouldBeTrue();
        inscriptions[1].Valider(Horloge).IsSuccess.ShouldBeTrue();
        inscriptions[1].MarquerTransferee(Horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IAnneeScolaireRepository>().Add(annee);
            s.GetRequiredService<IClasseRepository>().Add(classe);
            foreach (var (identite, eleve) in eleves)
            {
                s.GetRequiredService<IIdentiteEleveRepository>().Add(identite);
                s.GetRequiredService<IEleveRepository>().Add(eleve);
            }

            inscriptions.ForEach(s.GetRequiredService<IInscriptionRepository>().Add);
        });

        await using var scope = Scope(ecole);
        var depot = scope.ServiceProvider.GetRequiredService<IInscriptionRepository>();

        (await depot.ElevesFacturablesAsync(annee.Id, Ct)).ShouldBe([eleves[0].Item2.Id]);
        (await depot.ElevesTransferesAsync(annee.Id, Ct)).ShouldBe([eleves[1].Item2.Id]);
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
        await scope.ServiceProvider.GetRequiredService<ScolariteDbContext>().SaveChangesAsync(Ct);
    }
}
