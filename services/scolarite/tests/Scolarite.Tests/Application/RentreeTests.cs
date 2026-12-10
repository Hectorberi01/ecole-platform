using System.Text;
using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application;
using Scolarite.Application.Eleves.Commands.ImporterEleves;
using Scolarite.Application.Eleves.Queries.ObtenirRapportImport;
using Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;
using Scolarite.Application.Eleves.Queries.RechercherEleves;
using Scolarite.Application.Referentiel.Queries.ListerClasses;
using static Scolarite.Tests.Application.Fakes.ScolariteDeTest;
using V1 = Scolarite.Contracts.V1;

namespace Scolarite.Tests.Application;

public sealed class RentreeTests : IDisposable
{
    private readonly ApplicationDeTest _app = Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task L_inscription_est_validee_au_paiement_des_frais()
    {
        var classe = await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        await _app.Tuteur(eleve.Id);
        var inscription = await _app.Inscrire(eleve.Id, classe);

        var tuteur = _app.Publicateur.De<V1.TuteurRattache>().ShouldHaveSingleItem();
        tuteur.NomTuteur.ShouldBe("Koffi HOUNGBÉDJI");
        tuteur.Telephone.ShouldBe("+2290197000001");
        _app.Publicateur.De<V1.InscriptionDemandee>().ShouldHaveSingleItem().TypeInscription.ShouldBe("Nouvelle");

        await _app.Recevoir(new Finance.Contracts.V1.FraisInscriptionPayes(Guid.CreateVersion7(), eleve.Id, inscription, Maintenant), LesEtoiles);
        await _app.Recevoir(new Finance.Contracts.V1.FraisInscriptionPayes(Guid.CreateVersion7(), eleve.Id, inscription, Maintenant), LesEtoiles);

        _app.Publicateur.De<V1.EleveInscrit>().ShouldHaveSingleItem().ClasseId.ShouldBe(classe);
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Secretaire);
        (await _app.Envoyer(new ListerClassesQuery())).Value.ShouldHaveSingleItem().Effectif.ShouldBe(1);
    }

    [Fact]
    public async Task Un_doublon_possible_est_signale_sans_bloquer()
    {
        await _app.Rentree(LesEtoiles);
        var premier = await _app.NouvelEleve(telephoneTuteur: "0197000001");

        var second = await _app.NouvelEleve(telephoneTuteur: "0197000001");

        second.DoublonsPossibles.ShouldBe([premier.IdentifiantPlateforme]);
        second.Matricule.ShouldNotBe(premier.Matricule);
    }

    [Fact]
    public async Task L_import_cree_les_lignes_valides_et_liste_les_autres()
    {
        await _app.Rentree(LesEtoiles);
        var fichier = """
            Nom;Prenoms;Sexe;DateNaissance;LieuNaissance;TelephoneTuteur
            Sossou;Awa;F;12/03/2014;Cotonou;0196000002
            Adjovi;Marc;X;01/02/2014;Porto-Novo;
            Dossou;Yao;M;31/02/2014;Abomey;
            Agbo;Rita;F;05/05/2013;Calavi;
            """;
        using var contenu = new MemoryStream(Encoding.UTF8.GetBytes(fichier));

        var rapport = (await _app.Envoyer(new ImporterElevesCommand(contenu))).Value;

        rapport.Crees.ShouldBe(2);
        rapport.Erreurs.Select(e => e.Ligne).ShouldBe([3, 4]);
        (await _app.Envoyer(new ObtenirRapportImportQuery(rapport.Id))).Value.Crees.ShouldBe(2);
        _app.Publicateur.De<V1.EleveCree>().Count().ShouldBe(2);
        (await _app.Envoyer(new RechercherElevesQuery(new Pagination(), "sossou"))).Value.Total.ShouldBe(1);
    }

    [Fact]
    public async Task Un_parent_ne_voit_que_la_fiche_de_ses_enfants()
    {
        await _app.Rentree(LesEtoiles);
        var afi = await _app.NouvelEleve("Afi");
        var autre = await _app.NouvelEleve("Kossi");
        var tuteur = await _app.Tuteur(afi.Id);
        var compte = Guid.CreateVersion7();
        await _app.Recevoir(new Identite.Contracts.V1.CompteTuteurLie(tuteur, compte, LesEtoiles.Value, Maintenant), LesEtoiles);

        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Parent);
        _app.Utilisateur.Id = compte;

        (await _app.Envoyer(new ObtenirFicheEleveQuery(afi.Id))).Value.Tuteurs.ShouldHaveSingleItem().Nom.ShouldBe("HOUNGBÉDJI");
        (await _app.Envoyer(new ObtenirFicheEleveQuery(autre.Id))).Error.ShouldBe(ScolariteErrors.EleveIntrouvable);
    }

    [Fact]
    public async Task Un_passage_decide_au_conseil_propose_la_reinscription()
    {
        await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();

        await _app.Recevoir(new Evaluation.Contracts.V1.DecisionConseilPrise(Guid.CreateVersion7(), eleve.Id, "Passage", Maintenant), LesEtoiles);
        await _app.Recevoir(new Evaluation.Contracts.V1.DecisionConseilPrise(Guid.CreateVersion7(), eleve.Id, "Felicitations", Maintenant), LesEtoiles);

        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Secretaire);
        (await _app.Envoyer(new RechercherElevesQuery(new Pagination()))).Value.Elements.Single().ReinscriptionProposee.ShouldBeTrue();
    }
}
