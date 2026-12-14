using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application;
using Scolarite.Application.Mobilite.Commands.AccepterTransfert;
using Scolarite.Application.Mobilite.Commands.AnnulerTransfert;
using Scolarite.Application.Mobilite.Commands.ConsentirTransfert;
using Scolarite.Application.Mobilite.Commands.DemanderTransfert;
using Scolarite.Application.Mobilite.Commands.DiffererLiberation;
using Scolarite.Application.Mobilite.Commands.LibererEleve;
using Scolarite.Application.Mobilite.Commands.RefuserTransfert;
using Scolarite.Application.Mobilite.Queries.ListerEcolesAccueil;
using Scolarite.Application.Mobilite.Queries.TransfertsEcole;
using Scolarite.Application.Mobilite.Queries.TransfertsEleve;
using Scolarite.Domain.Mobilite;
using Scolarite.Tests.Application.Fakes;
using V1 = Scolarite.Contracts.V1;
using static Scolarite.Tests.Application.Fakes.ScolariteDeTest;

namespace Scolarite.Tests.Application;

public sealed class TransfertTests : IDisposable
{
    private readonly ApplicationDeTest _app = Creer();
    private readonly Guid _compteParent = Guid.CreateVersion7();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_transfert_va_de_la_demande_du_parent_a_l_accueil_dans_la_nouvelle_ecole()
    {
        var (eleve, classeAccueil) = await Preparer();

        var demande = (await _app.Envoyer(new DemanderTransfertCommand(eleve, LePhare.Value))).Value;
        (await _app.Envoyer(new ConsentirTransfertCommand(demande, ConfirmationOtpDeTest.Code))).IsSuccess.ShouldBeTrue();
        var suivi = (await _app.Envoyer(new TransfertsEleveQuery(eleve))).Value.ShouldHaveSingleItem();
        (suivi.Id, suivi.Statut, suivi.EcoleAccueilId).ShouldBe((demande, "Consenti", LePhare.Value));
        _app.Utilisateur.Devient(LePhare.Value, Roles.Secretaire);
        var arrivee = (await _app.Envoyer(new TransfertsEcoleQuery())).Value.ShouldHaveSingleItem();
        (arrivee.Arrivee, arrivee.NomEleve, arrivee.Statut).ShouldBe((true, null, "Consenti"));
        (await _app.Envoyer(new AccepterTransfertCommand(demande, classeAccueil))).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Directeur);
        var depart = (await _app.Envoyer(new TransfertsEcoleQuery())).Value.ShouldHaveSingleItem();
        (depart.Arrivee, depart.Statut).ShouldBe((false, "Accepte"));
        depart.NomEleve.ShouldNotBeNullOrWhiteSpace();
        (await _app.Envoyer(new LibererEleveCommand(demande))).IsSuccess.ShouldBeTrue();

        // Une étape par école : clôture au nom de l'origine, accueil au nom de la nouvelle école.
        var libere = _app.Publicateur.De<V1.EleveLibere>().ShouldHaveSingleItem();
        _app.Publicateur.TenantDe(libere).ShouldBe(LesEtoiles.Value);
        await _app.Recevoir(libere, LesEtoiles);
        await _app.Recevoir(libere, LesEtoiles);
        var dossier = _app.Publicateur.De<V1.DossierTransfere>().ShouldHaveSingleItem();
        _app.Publicateur.TenantDe(dossier).ShouldBe(LePhare.Value);
        await _app.Recevoir(dossier, LePhare);
        await _app.Recevoir(dossier, LePhare);

        _app.Service<DemandesTransfertEnMemoire>().Tous.Single().Statut.ShouldBe(StatutTransfert.Accueilli);
        _app.Publicateur.De<V1.DossierTransfere>().ShouldHaveSingleItem().Elements.ShouldNotContain("Paiements");
        _app.Publicateur.De<V1.EleveTransfere>().ShouldHaveSingleItem().EleveOrigineId.ShouldBe(eleve);
        var accueil = _app.Publicateur.De<V1.EleveAccueilliParTransfert>().ShouldHaveSingleItem();
        accueil.EcoleAccueilId.ShouldBe(LePhare.Value);
        _app.Publicateur.De<V1.InscriptionDemandee>().Last().TypeInscription.ShouldBe("Transfert");
        _app.Publicateur.De<V1.InscriptionTransferee>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Le_parent_annule_le_transfert_tant_que_l_eleve_n_est_pas_libere()
    {
        var (eleve, _) = await Preparer();
        var demande = (await _app.Envoyer(new DemanderTransfertCommand(eleve, LePhare.Value))).Value;

        (await _app.Envoyer(new AnnulerTransfertCommand(demande, "  "))).IsFailure.ShouldBeTrue();
        (await _app.Envoyer(new AnnulerTransfertCommand(demande, "Nous restons à Calavi"))).IsSuccess.ShouldBeTrue();

        var annulee = _app.Service<DemandesTransfertEnMemoire>().Tous.Single();
        (annulee.Statut, annulee.MotifAnnulation).ShouldBe((StatutTransfert.Annule, "Nous restons à Calavi"));
        (await _app.Envoyer(new AnnulerTransfertCommand(demande, "Encore"))).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public async Task L_ecole_d_accueil_refuse_avant_d_accepter()
    {
        var (eleve, classeAccueil) = await Preparer();
        var demande = (await _app.Envoyer(new DemanderTransfertCommand(eleve, LePhare.Value))).Value;
        (await _app.Envoyer(new ConsentirTransfertCommand(demande, ConfirmationOtpDeTest.Code))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Secretaire);
        (await _app.Envoyer(new RefuserTransfertCommand(demande, "Classe complète"))).Error.ShouldBe(ScolariteErrors.TransfertIntrouvable);
        _app.Utilisateur.Devient(LePhare.Value, Roles.Secretaire);
        (await _app.Envoyer(new RefuserTransfertCommand(demande, "Classe complète"))).IsSuccess.ShouldBeTrue();

        var refusee = _app.Service<DemandesTransfertEnMemoire>().Tous.Single();
        (refusee.Statut, refusee.MotifAnnulation).ShouldBe((StatutTransfert.Annule, "Refusé par l'école d'accueil : Classe complète"));
        (await _app.Envoyer(new AccepterTransfertCommand(demande, classeAccueil))).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public async Task Le_parent_voit_les_autres_ecoles_et_son_groupe()
    {
        var annuaire = _app.Service<AnnuaireEnMemoire>();
        var groupe = Guid.CreateVersion7();
        annuaire.Ecoles.AddRange([new(LesEtoiles.Value, "Les Étoiles", groupe), new(LePhare.Value, "Le Phare", groupe), new(Guid.CreateVersion7(), "Autre", null)]);
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Parent);

        var ecoles = (await _app.Envoyer(new ListerEcolesAccueilQuery())).Value;

        ecoles.Select(e => (e.Nom, e.MemeGroupe)).ShouldBe([("Le Phare", true), ("Autre", false)]);
    }

    [Fact]
    public async Task Seul_un_tuteur_de_l_eleve_consent()
    {
        var (eleve, _) = await Preparer();
        var demande = (await _app.Envoyer(new DemanderTransfertCommand(eleve, LePhare.Value))).Value;

        _app.Utilisateur.Id = Guid.CreateVersion7();

        (await _app.Envoyer(new ConsentirTransfertCommand(demande, ConfirmationOtpDeTest.Code))).Error.ShouldBe(ScolariteErrors.PasTuteur);
    }

    [Fact]
    public async Task Dans_un_meme_groupe_le_consentement_est_automatique_et_l_origine_peut_differer()
    {
        _app.Service<AnnuaireEnMemoire>().MemeGroupe.UnionWith([LesEtoiles, LePhare]);
        var (eleve, classeAccueil) = await Preparer();
        var demande = (await _app.Envoyer(new DemanderTransfertCommand(eleve, LePhare.Value))).Value;

        _app.Publicateur.De<V1.TransfertConsenti>().ShouldHaveSingleItem().Automatique.ShouldBeTrue();
        _app.Utilisateur.Devient(LePhare.Value, Roles.Directeur);
        (await _app.Envoyer(new AccepterTransfertCommand(demande, classeAccueil))).IsSuccess.ShouldBeTrue();

        // Même groupe : libération automatique, rien à différer.
        _app.Publicateur.De<V1.EleveLibere>().ShouldHaveSingleItem().Automatique.ShouldBeTrue();
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Directeur);
        (await _app.Envoyer(new DiffererLiberationCommand(demande, "Livres de la bibliothèque non rendus"))).IsFailure.ShouldBeTrue();
    }

    /// <summary>Élève inscrit aux Étoiles avec un parent au compte lié ; une classe ouverte au Phare.</summary>
    private async Task<(Guid Eleve, Guid ClasseAccueil)> Preparer()
    {
        var classeAccueil = await _app.Rentree(LePhare);
        var classe = await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        var tuteur = await _app.Tuteur(eleve.Id);
        var inscription = await _app.Inscrire(eleve.Id, classe);
        await _app.Recevoir(new Finance.Contracts.V1.FraisInscriptionPayes(Guid.CreateVersion7(), eleve.Id, inscription, Maintenant), LesEtoiles);
        await _app.Recevoir(new Identite.Contracts.V1.CompteTuteurLie(tuteur, _compteParent, LesEtoiles.Value, Maintenant), LesEtoiles);
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Parent);
        _app.Utilisateur.Id = _compteParent;
        return (eleve.Id, classeAccueil);
    }
}
